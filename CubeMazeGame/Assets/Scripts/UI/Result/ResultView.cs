using System;
using System.Collections;
using System.Collections.Generic;
using Data;
using Home;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Result
{
    public class ResultView : ResultPresenterView
    {
        [SerializeField]
        private TMP_Text clearTimeText;

        [SerializeField]
        private TMP_Text bestTimeText;

        [SerializeField]
        private TMP_Text levelText;

        [SerializeField]
        private TMP_Text expText;

        [SerializeField]
        private TMP_Text expPlusText;

        [SerializeField]
        private Slider expSlider;

        private IResultEventDelegate resultEventDelegate;
        public override void Init(string timerText)
        {
            clearTimeText.text = timerText;
        }

        public override void SetEventDelegate(IResultEventDelegate eventDelegate)
        {
            resultEventDelegate = eventDelegate;
        }
    }
}
