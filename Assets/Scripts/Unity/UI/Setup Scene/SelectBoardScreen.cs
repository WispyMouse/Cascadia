namespace Cascadia.Unity.UI.SetupScene
{
    using UnityEngine;
    using UnityEngine.UI;
    using Cascadia.Unity;
    using TMPro;

    public class SelectBoardScreen : MonoBehaviour
    {
        [Header("Internal Components")]
        [SerializeReference]
        private Slider widthSlider;
        [SerializeReference]
        private TMP_Text widthValueLabel;
        [SerializeReference]
        private Slider heightSlider;
        [SerializeReference]
        private TMP_Text heightValueLabel;
        [SerializeReference]
        private Slider stallSlider;
        [SerializeReference]
        private TMP_Text stallValueLabel;
        [SerializeReference]
        private DescriberGridPainter describerPainter;

        private void Start()
        {
            this.widthSlider.SetValueWithoutNotify(PersistentGameConfiguration.Singleton.Width);
            this.widthValueLabel.text = PersistentGameConfiguration.Singleton.Width.ToString();
            this.heightSlider.SetValueWithoutNotify(PersistentGameConfiguration.Singleton.Height);
            this.heightValueLabel.text = PersistentGameConfiguration.Singleton.Height.ToString();
            this.stallSlider.SetValueWithoutNotify(PersistentGameConfiguration.Singleton.StallTurn);
            this.stallValueLabel.text = this.DescribeStallTurnLogic(PersistentGameConfiguration.Singleton.StallTurn);
            this.describerPainter.Paint(PersistentGameConfiguration.Singleton.GameConfiguration);
        }

        public void UpdateFromSliders(int _)
        {
            PersistentGameConfiguration.Singleton.UpdateWidth(Mathf.RoundToInt(this.widthSlider.value));
            this.widthValueLabel.text = PersistentGameConfiguration.Singleton.Width.ToString();
            PersistentGameConfiguration.Singleton.UpdateHeight(Mathf.RoundToInt(this.heightSlider.value));
            this.heightValueLabel.text = PersistentGameConfiguration.Singleton.Height.ToString();
            PersistentGameConfiguration.Singleton.UpdateStall(Mathf.RoundToInt(this.stallSlider.value));
            this.stallValueLabel.text = this.DescribeStallTurnLogic(PersistentGameConfiguration.Singleton.StallTurn);
            this.describerPainter.Paint(PersistentGameConfiguration.Singleton.GameConfiguration);
        }

        private string DescribeStallTurnLogic(int stallTurn)
        {
            if (stallTurn <= 0)
            {
                return $"[OFF]";
            }

            if (stallTurn == 1)
            {
                return $"1 turn";
            }

            return $"{stallTurn} turns";
        }
    }
}
