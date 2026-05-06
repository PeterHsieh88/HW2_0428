namespace HW2_0428
{
    public partial class Form1 : Form
    {
        private List<string> _leftList;
        private List<string> _rightList;
        public Form1()
        {
            InitializeComponent();
            CreatList();
            SetSelectionmode();
            ChangeData();
        }

        private void CreatList()
        {
            _leftList = new List<string>
            {
                "農夫","狼","羊","草"
            };
            _rightList = new List<string>
            {
            };
        }
        private void SetSelectionmode()
        {
            listBox1.SelectionMode = SelectionMode.MultiSimple;
            listBox2.SelectionMode = SelectionMode.MultiSimple;
        }

        private void ChangeData()
        {
            listBox1.DataSource = null;
            listBox2.DataSource = null;
            listBox1.DataSource = _leftList;
            listBox2.DataSource = _rightList;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count > 0 && listBox1.SelectedItems.Count <= 2)
            {
                foreach (var item in listBox1.SelectedItems)
                {
                    string s = (string)item;
                    _leftList.Remove(s);
                    _rightList.Add(s);
                }
                ChangeData();
            }
            CheckGameOver();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItems.Count > 0 && listBox2.SelectedItems.Count <= 2)
            {
                foreach (var item in listBox2.SelectedItems)
                {
                    string s = (string)item;
                    _rightList.Remove(s);
                    _leftList.Add(s);
                }
                ChangeData();
            }
            CheckGameOver();
        }

        private void CheckGameOver()
        {
            if (!_leftList.Contains("農夫"))
            {
                if (_leftList.Contains("狼") && _leftList.Contains("羊"))
                {
                    MessageBox.Show("狼把羊吃囉!");
                }
                else if (_leftList.Contains("草") && _leftList.Contains("羊"))
                {
                    MessageBox.Show("羊把草吃囉!");
                }
            }

            if (!_rightList.Contains("農夫"))
            {
                if (_rightList.Contains("狼") && _rightList.Contains("羊"))
                {
                    MessageBox.Show("狼把羊吃囉!");
                }
                else if (_rightList.Contains("草") && _rightList.Contains("羊"))
                {
                    MessageBox.Show("羊把草吃囉!");
                }
            }

            if (_rightList.Count == 4)
            {
                MessageBox.Show("恭閜過關!!");
            }
        }

    }
}
