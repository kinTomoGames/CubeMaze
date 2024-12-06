using Home;
using UnityEngine;
using UnityEngine.UI;

namespace Header
{
    public class HeaderView : HeaderPresenterView
    {
        [SerializeField]
        private Text levelText = default;

        [SerializeField]
        private Text nameText = default;

        private IHeaderEventDelegate headerEventDelegate;

        public override void Init()
        {
            levelText.text = "Lv. 890";
            nameText.text = "テストネームです";
        }

        public override void SetEventDelegate(IHeaderEventDelegate eventDelegate)
        {
            headerEventDelegate = eventDelegate;
        }
    }
}
