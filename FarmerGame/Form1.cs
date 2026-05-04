namespace FarmerGame
{
    public partial class Form1 : Form
    {
        private List<string> _leftList;
        private List<string> _rightList;
        private List<List<string>> _leftListTemp;
        private List<List<string>> _rightListTemp;

        public Form1()
        {
            InitializeComponent();
            CreateData();
            SetSelectionMode();
            ChangeData();
            button1.Enabled = true;
            button2.Enabled = false;
        }

        private void CreateData()
        {
            _leftList = new List<string>
                {
                   "農夫",
                   "綿羊",
                   "牧草",
                   "野狼"
                };
            _rightList = new List<string>();
            _leftListTemp = [new List<string>(_leftList)];
            _rightListTemp = [new List<string>(_rightList)];
        }
        private void SetSelectionMode()
        {
            listBox1.SelectionMode = SelectionMode.One;
            listBox2.SelectionMode = SelectionMode.One;
        }
        private void ChangeData()
        {
            listBox1.DataSource = null;
            listBox2.DataSource = null;
            listBox1.DataSource = _leftList;
            listBox2.DataSource = _rightList;
        }
        private void IsFail(List<string> list)
        {
            var isThereFarmer = list.Any((x) => x == "農夫");
            var isThereSheep = list.Any((x) => x == "綿羊");
            var isOnlyGrass = list.Any((x) => x == "牧草");
            var isOnlyWolf = list.Any((x) => x == "野狼");
            if (isThereFarmer && !isThereSheep)
            {
                if (!isOnlyGrass || !isOnlyWolf)
                {
                    MessageBox.Show("你失敗了...遊戲結束");
                    button1.Enabled = false;
                    button2.Enabled = false;
                    button3.Enabled = false;
                }
            }
        }
        private void IsWinOfRight(List<string> list)
        {
            var isThereFarmer = list.Any((x) => x == "農夫");
            var isThereSheep = list.Any((x) => x == "綿羊");
            var isThereGrass = list.Any((x) => x == "牧草");
            var isThereWolf = list.Any((x) => x == "野狼");
            if (isThereFarmer && isThereGrass && isThereSheep && isThereWolf)
            {
                MessageBox.Show("你獲勝了!遊戲結束");
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;
                button4.Enabled = false;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveTemp();
            MoveCheck(_leftList, _rightList, listBox1);
            ResetButton();
            ChangeData();
            IsFail(_leftList);
            IsFail(_rightList);
            IsWinOfRight(_rightList);
        }

        private void MoveCheck(List<string> list1, List<string> list2, ListBox listBox)
        {
            string theFarmer = list1.Single((x) => x == "農夫");

            if (listBox.SelectedItem != null && listBox.SelectedItem != "農夫")
            {
                string item = (string)listBox.SelectedItem;
                list1.Remove(item);
                list1.Remove(theFarmer);
                list2.Add(item);
                list2.Add(theFarmer);
            }
            else
            {
                list1.Remove(theFarmer);
                list2.Add(theFarmer);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveTemp();
            MoveCheck(_rightList, _leftList, listBox2);
            ResetButton();
            ChangeData();
            IsFail(_leftList);
            IsFail(_rightList);
            IsWinOfRight(_rightList);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SaveTemp();
            RoundMove(_leftList, _rightList);
            ResetButton();
            ChangeData();
            IsFail(_leftList);
            IsFail(_rightList);
            IsWinOfRight(_rightList);
        }

        private void RoundMove(List<string> list1, List<string> list2)
        {

            var isThereFarmerInList1 = list1.Any((x) => x == "農夫");
            if (isThereFarmerInList1)
            {
                MoveCheck(list1, list2, listBox1);
                button1.Enabled = false;
                button2.Enabled = true;
            }
            else
            {
                MoveCheck(list2, list1, listBox2);
                button1.Enabled = true;
                button2.Enabled = false;
            }

        }
        private void SaveTemp()
        {
            _leftListTemp.Add(new List<string>(_leftList));
            _rightListTemp.Add(new List<string>(_rightList));
        }
        private void LoadTemp()
        {
            _leftList = _leftListTemp[_leftListTemp.Count - 1];
            _rightList = _rightListTemp[_rightListTemp.Count - 1];
            _leftListTemp.RemoveAt(_leftListTemp.Count - 1);
            _rightListTemp.RemoveAt(_rightListTemp.Count - 1);
        }
        private void ResetButton()
        {
            bool isThisFarmer = _leftList.Exists((x) => x == "農夫");
            if (isThisFarmer)
            {
                button1.Enabled = true;
                button2.Enabled = false;
            }
            else
            {
                button1.Enabled = false;
                button2.Enabled = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_leftListTemp.Count == 0) return;
            LoadTemp();
            ChangeData();
            ResetButton();
        }
    }
}
