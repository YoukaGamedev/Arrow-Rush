//using UnityEngine;
//using UnityEngine.UI;

//namespace Logcat.ArrowRush
//{
//    public class ArrowRushDailyRewardNode : MonoBehaviour
//    {
//        public int _id;
//        public int rewardAmount = 1;
//        public CanvasGroup canvasGroup;
//        public Text dayText;
//        public Text rewardText;
//        public GameObject getButton;
//        public GameObject tickIcon;

//        // public void SetUp(int id)
//        // {
//        //     _id = id;
//        //     dayText.text = string.Format("DAY {0}", _id + 1);
//        //     rewardText.text = string.Format("{0}", rewardAmount);
//        // }

//        public void UpdateStatus(int currDay)
//        {
//            int id = currDay;

//            tickIcon.SetActive(false);
//            canvasGroup.alpha = 0.5f;
//            canvasGroup.interactable = false;

//            if (_id == id)
//            {
//                canvasGroup.alpha = 1.0f;
//                canvasGroup.interactable = true;
//                tickIcon.SetActive(false);
//                getButton.SetActive(true);
//            }
//            else if (_id < id)
//            {
//                tickIcon.SetActive(true);
//                getButton.SetActive(false);
//            }
//        }
//    }
//}