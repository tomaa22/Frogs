namespace Frogs
{
    public partial class FormGame : Form
    {
        Bitmap leftFrog, rightFrog, emptyFrog;
        int[] gameField = { 1, 1, 1, 1, 0, 2, 2, 2, 2 };
        int indexEmptyCell = 4;
        int countSteps = 0;

        void showGameFild()
        {
            for (int i = 0; i < gameField.Length; i++)
            {
                switch (gameField[i])
                {
                    case 1: dataGridViewFrogs.Rows[0].Cells[i].Value = leftFrog; break;
                    case 2: dataGridViewFrogs.Rows[0].Cells[i].Value = rightFrog; break;
                    default: dataGridViewFrogs.Rows[0].Cells[i].Value = emptyFrog; break;
                }
            }
        }
        public FormGame()
        {
            InitializeComponent();
            leftFrog = new Bitmap("images/frog1.png");
            rightFrog = new Bitmap("images/frog2.png");
            emptyFrog = new Bitmap("images/list.png");
            showGameFild();
        }



        private void dataGridViewFrogs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int column = e.ColumnIndex;
            if (Math.Abs(column - indexEmptyCell) <= 2)
            {

                gameField[indexEmptyCell] = gameField[column];
                gameField[column] = 0;
                indexEmptyCell = column;
                countSteps++;
                label1.Text= countSteps.ToString();
                showGameFild();
                showGameFild();
            }
            else
            {
                MessageBox.Show("так ходить нельзя!!");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
