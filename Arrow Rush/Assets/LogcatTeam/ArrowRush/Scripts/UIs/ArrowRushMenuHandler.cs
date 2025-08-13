using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

namespace Logcat.ArrowRush
{
    public class ArrowRushMenuHandler : MonoBehaviour
    {
        private static ArrowRushMenuHandler _i = null;
        public static ArrowRushMenuHandler I
        {
            get
            {
                return _i;
            }
        }
        private ArrowRushMenuEntity[] _menus;
        private List<ArrowRushMenuEntity> _menuStack = new List<ArrowRushMenuEntity>();
        public int sortingOrder { get; set; }
        private ArrowRushMenuEntity _lasMenu;
        private List<ArrowRushMenuEntity> _activedMenus = new List<ArrowRushMenuEntity>();
        public List<ArrowRushMenuEntity> ActivedMenus { get { return _activedMenus; } }

        public void OnMenuEnable(ArrowRushMenuEntity menu)
        {
            if (menu == null)
                return;
            CheckNull();

            if (!_activedMenus.Contains(menu))
                _activedMenus.Add(menu);

            // resort
            _activedMenus.Sort(ArrowRushMenuEntity.SortingOrderSort);
            _lasMenu = _activedMenus[0];

            bool haveModalUI = false;
            for (int q = 0; q < _activedMenus.Count; q++)
            {
                if (haveModalUI)
                    _activedMenus[q].DisableRaycaster();
                else
                    _activedMenus[q].EnableRaycaster();

                if (!haveModalUI && _activedMenus[q].IsModalUI())
                    haveModalUI = true;
            }
        }

        private void CheckNull()
        {
            for (int q = _activedMenus.Count - 1; q >= 0; q--)
            {
                if (_activedMenus[q] == null)
                    _activedMenus.RemoveAt(q);
            }

            for (int q = _menuStack.Count - 1; q >= 0; q--)
            {
                if (_menuStack[q] == null)
                    _menuStack.RemoveAt(q);
            }
        }

        public void OnMenuDisable(ArrowRushMenuEntity menu)
        {
            if (menu == null)
                return;
            CheckNull();

            _activedMenus.Remove(menu);
            if (_activedMenus.Count > 0)
                _lasMenu = _activedMenus[0];

            bool haveModalUI = false;
            for (int q = 0; q < _activedMenus.Count; q++)
            {
                if (haveModalUI)
                    _activedMenus[q].DisableRaycaster();
                else
                    _activedMenus[q].EnableRaycaster();

                if (!haveModalUI && _activedMenus[q].IsModalUI())
                    haveModalUI = true;
            }
        }

        void Awake()
        {
            if (_i == null)
            {
                _i = this;
                DontDestroyOnLoad(this.gameObject);
                {
                    _menus = new ArrowRushMenuEntity[this.transform.childCount];
                    for (int w = 0; w < this.transform.childCount; w++)
                    {
                        _menus[w] = this.transform.GetChild(w).GetComponent<ArrowRushMenuEntity>();
                        _menus[w].SetIndex(w);
                    }
                }
            }
            else if (_i != this)
            {
                Destroy(this.gameObject);
            }
        }

        public void HideAllMenus()
        {
            for (int w = 0; w < _menus.Length; w++)
            {
                _menus[w].Enable(false);
                _menus[w].Show(false);
            }
            _menuStack.Clear();
        }

        public void ClearMenuStack()
        {
            _menuStack.Clear();
        }

        public bool IsMenuShowing(Type menuType)
        {
            GameObject obj = GetMenuObj(menuType);
            if (obj && obj.activeSelf)
                return true;
            return false;
        }

        public bool IsMenuNotShowing(Type menuType)
        {
            return !IsMenuShowing(menuType);
        }

        public bool IsMenuEnabled(Type menuType)
        {
            for (int w = 0; w < _activedMenus.Count; w++)
            {
                ArrowRushMenuEntity menu = _activedMenus[w];
                if (menu.GetType() == menuType)
                    return true;
            }
            return false;
        }

        public ArrowRushMenuEntity GetCurrMenu()
        {
            if (_menuStack.Count == 0)
                return null;
            return _menuStack[_menuStack.Count - 1];
        }

        public void GotoMenu(Type menuType, bool bReplaceStack = false, bool bReplaceLast = false)
        {
            ArrowRushMenuEntity newMenu = GetMenu(menuType);
            if (newMenu == null)
                return;
            CheckNull();

            ArrowRushMenuEntity currObj = GetCurrMenu();
            if (bReplaceStack)
                _menuStack.Clear();
            else if (currObj && bReplaceLast)
                _menuStack.Remove(currObj);

            if (currObj)
                currObj.Enable(false);

            newMenu.UpdateSortingOrder();
            newMenu.Show(false);
            newMenu.Enable(true);
            newMenu.Show(true);

            if (_menuStack.Contains(newMenu))
                _menuStack.Remove(newMenu);
            _menuStack.Add(newMenu);
        }

        public void GotoMenu(ArrowRushMenuEntity gotoPage, bool bReplaceStack = false)
        {
            CheckNull();

            ArrowRushMenuEntity currObj = GetCurrMenu();
            if (currObj)
                currObj.Enable(false);
            if (bReplaceStack)
                _menuStack.Clear();

            gotoPage.UpdateSortingOrder();
            gotoPage.Show(false);
            gotoPage.Enable(true);
            gotoPage.Show(true);
            if (_menuStack.Contains(gotoPage))
                _menuStack.Remove(gotoPage);
            _menuStack.Add(gotoPage);
        }

        public void PopMenu()
        {
            CheckNull();

            if (_menuStack.Count == 0)
                return;

            ArrowRushMenuEntity mapUI = _menuStack[_menuStack.Count - 1];
            mapUI.Enable(false);
            _menuStack.RemoveAt(_menuStack.Count - 1);
            if (_menuStack.Count <= 0)
                return;
            mapUI = _menuStack[_menuStack.Count - 1];
            mapUI.UpdateSortingOrder();
            mapUI.Show(false);
            mapUI.Enable(true);
            mapUI.Show(true);
        }

        public void UpdateSortingOrder(Type menuType)
        {
            ArrowRushMenuEntity obj = GetMenu(menuType);
            if (obj != null)
                obj.SetSortingOrder(++sortingOrder);
        }

        public bool IsCurrMenu(Type menuType)
        {
            ArrowRushMenuEntity obj = GetCurrMenu();
            if (obj != null && obj.GetType() == menuType)
                return true;
            return false;
        }

        public GameObject GetMenuObj(Type menuType)
        {
            for (int w = 0; w < _menus.Length; w++)
            {
                ArrowRushMenuEntity obj = _menus[w];
                if (obj.GetType() == menuType)
                    return obj.gameObject;
            }
            return null;
        }

        public ArrowRushMenuEntity GetMenu(Type menuType)
        {
            for (int w = 0; w < _menus.Length; w++)
            {
                ArrowRushMenuEntity obj = _menus[w];
                if (obj.GetType() == menuType)
                    return obj;
            }
            return null;
        }

        public T GetMenu<T>()
        {
            GameObject obj = GetMenuObj(typeof(T));
            if (obj == null || obj.GetComponent<T>() == null)
                return default(T);
            return obj.GetComponent<T>();
        }

        public void Show(Type menuType, bool bShow)
        {
            ArrowRushMenuEntity obj = GetMenu(menuType);
            if (obj != null)
                obj.Show(bShow);
        }

        public void Enable(Type menuType, bool bEnable)
        {
            ArrowRushMenuEntity obj = GetMenu(menuType);
            if (obj != null)
                obj.Enable(bEnable);
        }

        public static void ButtonClicked()
        {
            ArrowRushAudioManager.ButtonClicked();
        }

        public bool HaveModalNode()
        {
            for (int q = 0; q < _activedMenus.Count; q++)
            {
                if (_activedMenus[q].IsModalUI())
                    return true;
            }
            return false;
        }
    }
}