using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Logcat.ArrowRush
{
    public class ArrowRushMovesHandler : MonoBehaviour
    {
        public Text moveText;
        private int _moves = 0;

        private void Update()
        {
            moveText.transform.localScale = Vector3.Lerp(moveText.transform.localScale, Vector3.one, 0.075f);
        }

        public void OnMoves()
        {
            _moves--;
            UpdateText();
            moveText.transform.localScale = Vector3.one * 1.5f;
        }

        public bool IsOutOfMoves() { return _moves <= 0; }


        public void AddMoves(int moves)
        {
            _moves += moves;
            UpdateText();
            moveText.transform.localScale = Vector3.one * 1.5f;
        }

        public void SetUp(int moves)
        {
            _moves = moves;
            UpdateText();
        }

        private void UpdateText()
        {
            moveText.text = _moves.ToString();
        }
    }
}