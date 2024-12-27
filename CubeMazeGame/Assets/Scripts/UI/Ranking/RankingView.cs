using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ranking
{
    public class RankingView : RankingPresenterView
    {
        [SerializeField]
        private TMP_Text mazeNameText = default;

        [SerializeField]
        private TMP_Text myRankingText = default;

        [SerializeField]
        private TMP_Text myRankingTimeText = default;

        private IRankingEventDelegate rankingEventDelegate;
        public override void Init(string mazeNameText)
        {
            this.mazeNameText.text = mazeNameText;
        }

        public override void SetEventDelegate(IRankingEventDelegate eventDelegate)
        {
            rankingEventDelegate = eventDelegate;
        }

        public void SetMyRankingInfo(int myRank, string myRankingTimeText)
        {
            myRankingText.text = myRank > 0 ? string.Format("{0}ˆÊ", myRank.ToString()) : "Œ—ŠO";
            this.myRankingTimeText.text = myRankingTimeText != null ? myRankingTimeText : "-";
        }
    }
}
