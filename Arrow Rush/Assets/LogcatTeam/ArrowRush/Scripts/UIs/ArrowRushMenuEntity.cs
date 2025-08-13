using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    [RequireComponent(typeof(Canvas))]
    [RequireComponent(typeof(CanvasGroup))]
    [RequireComponent(typeof(GraphicRaycaster))]
    public class ArrowRushMenuEntity : MonoBehaviour
    {
        [SerializeField] protected bool dontUseRaycaster = false;
        [SerializeField] protected bool dontChangeOrder = false;

        [HideInInspector] public CanvasGroup canvasGroup;
        [HideInInspector] public Image darkBG;
        [HideInInspector] private Button[] _buttons;
        [HideInInspector] protected Canvas _canvas;
        [HideInInspector] protected GraphicRaycaster _raycaster = null;


        protected float _transitionFactor;
        public float TransitionFactor { get { return _transitionFactor; } set { _transitionFactor = value; } }
        private float _velocity = 0.0f;
        private float _smoothDampTime = 0.15f;
        protected int _index = -1;
        protected float _timer = 0.0f;
        protected Helper _helper = new Helper();

        public virtual void Awake()
        {
            SetUp();

            _transitionFactor = 0.0f;
            if (canvasGroup)
                canvasGroup.alpha = 0.0f;
            Enable(false);
            Show(false);
        }

        public void SetUp()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            _canvas = GetComponent<Canvas>();
            Transform dark = transform.Find("DarkPanel");
            if (dark)
                darkBG = dark.GetComponent<Image>();
            _buttons = GetComponentsInChildren<Button>(true);
            _raycaster = GetComponent<GraphicRaycaster>();

            for (int q = 0; q < _buttons.Length; q++)
            {
                Button button = _buttons[q];
                if (button)
                {
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() => OnButtonClicked(ref button));
                }
            }

            if (dontUseRaycaster)
                DisableRaycaster();
        }

        public virtual void Update()
        {
            if (IsEnabled())
            {
                _transitionFactor = Mathf.SmoothDamp(_transitionFactor, 1.0f, ref _velocity, _smoothDampTime * Time.timeScale);
            }
            else
            {
                _transitionFactor = Mathf.SmoothDamp(_transitionFactor, 0.0f, ref _velocity, _smoothDampTime * Time.timeScale);
                if (_transitionFactor < 0.01f)
                {
                    Show(false);
                }
            }
            canvasGroup.alpha = _transitionFactor;
            _timer += Time.deltaTime;

            if (IsEnabled())
            {
                if (ShouldHide())
                {
                    canvasGroup.alpha = 0.0f;
                    if (_raycaster.enabled || canvasGroup.interactable)
                    {
                        _raycaster.enabled = false;
                        canvasGroup.interactable = false;
                    }

                }
                else
                {
                    canvasGroup.alpha = 1.0f;
                    if (!_raycaster.enabled || !canvasGroup.interactable)
                    {
                        _raycaster.enabled = true;
                        canvasGroup.interactable = true;
                    }
                }
            }
        }

        public virtual void Enable(bool bEnable)
        {
            canvasGroup.blocksRaycasts = bEnable;
            if (bEnable)
            {
                this.gameObject.SetActive(true);
                _timer = 0.0f;
            }

            if (bEnable)
            {
                UpdateSortingOrder();
                if (ArrowRushMenuHandler.I)
                {
                    ArrowRushMenuHandler.I.OnMenuEnable(this);
                }
            }
            else
            {
                if (ArrowRushMenuHandler.I)
                {
                    ArrowRushMenuHandler.I.OnMenuDisable(this);
                }
            }
        }

        public bool IsEnabled()
        {
            return canvasGroup.blocksRaycasts;
        }

        public void Show(bool bShow)
        {
            this.gameObject.SetActive(bShow);
        }

        public virtual bool ShouldHide()
        {
            return _helper.ShouldHide();
        }

        protected virtual void OnDisable()
        {
            _transitionFactor = 0.0f;
            canvasGroup.alpha = 0.0f;
        }

        public void SetSortingOrder(int sortingOrder)
        {
            _canvas.sortingOrder = sortingOrder;
        }

        public int GetSortingOrder()
        {
            if (_canvas == null)
                return 0;
            return _canvas.sortingOrder;
        }

        public void UpdateSortingOrder()
        {
            if (GetSortingOrder() != short.MaxValue && !dontChangeOrder)
                SetSortingOrder(++ArrowRushMenuHandler.I.sortingOrder);
        }

        public void EnableRaycaster()
        {
            if (dontUseRaycaster)
                return;
            if (_raycaster != null)
                _raycaster.enabled = true;
        }

        public void DisableRaycaster()
        {
            _raycaster.enabled = false;
        }

        public virtual bool IsModalUI()
        {
            if (dontUseRaycaster)
                return false;
            return darkBG != null && darkBG.raycastTarget;
        }

        public void SetIndex(int index) { _index = index; }
        public int GetIndex() { return _index; }

        public virtual void OnButtonClicked(ref Button button)
        {
            Debug.Log(button.gameObject.name);
            ArrowRushMenuHandler.ButtonClicked();
        }

        public static int SortingOrderSort(ArrowRushMenuEntity m1, ArrowRushMenuEntity m2)
        {
            if (m1 == m2)
                return 0;
            if (m1.GetSortingOrder() > m2.GetSortingOrder())
                return -1;
            if (m1.GetSortingOrder() == m2.GetSortingOrder())
                return 0;
            return 1;
        }
        public static bool IsName(Button b, string bname) { return string.Compare(b.name, bname) == 0; }

        public class Helper
        {
            private List<ArrowRushMenuEntity> _list = new List<ArrowRushMenuEntity>();
            private bool _hasChanged = false;
            private bool _statusRem = false;

            public void Clear()
            {
                _list.Clear();
            }

            public void AddMenu(System.Type t)
            {
                if (ArrowRushMenuHandler.I == null)
                    return;

                ArrowRushMenuEntity menu = ArrowRushMenuHandler.I.GetMenu(t);
                if (menu != null && !_list.Contains(menu))
                    _list.Add(menu);
            }

            public void AddMenu(ArrowRushMenuEntity ui)
            {
                if (ui != null && !_list.Contains(ui))
                    _list.Add(ui);
            }

            public bool ShouldHide()
            {
                if (_list.Count == 0)
                    return false;

                _hasChanged = false;
                bool ret = false;

                for (int q = 0; q < _list.Count; q++)
                {
                    if (_list[q] != null && _list[q].IsEnabled())
                    {
                        ret = true;
                        break;
                    }
                }

                _hasChanged = _statusRem != ret;
                _statusRem = ret;

                return ret;
            }

            public bool HasChanged() { return _hasChanged; }
        }
    }
}