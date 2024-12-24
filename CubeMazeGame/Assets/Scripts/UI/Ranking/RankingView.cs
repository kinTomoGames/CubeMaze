using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Ranking
{
    public class RankingView : RankingPresenterView
    {

        private IRankingEventDelegate rankingEventDelegate;
        public override void Init()
        {
        }

        public override void SetEventDelegate(IRankingEventDelegate eventDelegate)
        {
            rankingEventDelegate = eventDelegate;
        }
    }
}
