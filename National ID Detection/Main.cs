using System;
using System.Windows.Forms;

namespace National_ID_Detection
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private string BirthCentury;
        private string BirthYear;
        private string BirthYearCentury;
        private string BirthMonth;
        private string BirthDay;
        private string Birth;
        private string BirthGovernorate;
        private string Gender;
        private readonly string[] GovernoratesOfEgypt = { "Cairo", "Alexandria", "Port Said", "Suez", "Damietta",
        "Dakahlia", "Sharkia", "Qaliubiya", "Kafr El-Sheikh", "Gharbiya" ,"Menoufia", "Beheira", "Ismailia", "Giza",
        "Beni Suef", "Fayoum", "Minya", "Assiut", "Sohag", "Qena", "Aswan", "Luxor", "Red Sea", "New Valley", "Matruh", "NorthSinai", "SouthSinai"};

        private void Form1_Load(object sender, EventArgs e)
        {
            NationalID.MaxLength = 14;
        }

        private void Detect_Click(object sender, EventArgs e)
        {
            NationalIDInformation();
        }

        private void NationalID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NationalIDInformation();
            }
        }

        private void NationalIDInformation()
        {
            if (NationalID.TextLength < 14 || NationalID.TextLength > 14)
            {
                _ = MessageBox.Show("Please enter a valid National ID and try again...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (NationalID.TextLength == 14)
            {
                //Century Of Birth ----------------
                if (NationalID.Text.StartsWith("2"))
                {
                    BirthCentury = "19";
                }
                else if (NationalID.Text.StartsWith("3"))
                {
                    BirthCentury = "20";
                }
                else
                {
                    _ = MessageBox.Show("Please enter a valid National ID and try again...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                //Birth Year --------------------------------------------------------------
                BirthYear = NationalID.Text.Substring(1, 2);
                switch (BirthCentury)
                {
                    case "19":
                        BirthYearCentury = "19" + BirthYear;
                        break;
                    case "20":
                        BirthYearCentury = "20" + BirthYear;
                        break;
                }
                //Birth Month -------------------------------------------------------------
                BirthMonth = NationalID.Text.Substring(3, 2);
                // Birth Day --------------------------------------------------------------
                BirthDay = NationalID.Text.Substring(5, 2);
                //Exporting Full Birth Date -----------------------------------------------
                Birth = BirthDay + "/" + BirthMonth + "/" + BirthYearCentury;
                BirthdayL.Text = Birth;

                //-------------------------------------------------------------------------
                //Birth Governorate -------------------------------------------------------
                BirthGovernorate = NationalID.Text.Substring(7, 2);
                switch (BirthGovernorate)
                {
                    case "88":
                        BirthareaL.Text = "Outside Egypt";
                        break;
                    case "01":
                        BirthareaL.Text = GovernoratesOfEgypt[0];
                        break;
                    case "02":
                        BirthareaL.Text = GovernoratesOfEgypt[1];
                        break;
                    case "03":
                        BirthareaL.Text = GovernoratesOfEgypt[2];
                        break;
                    case "04":
                        BirthareaL.Text = GovernoratesOfEgypt[3];
                        break;
                    case "11":
                        BirthareaL.Text = GovernoratesOfEgypt[4];
                        break;
                    case "12":
                        BirthareaL.Text = GovernoratesOfEgypt[5];
                        break;
                    case "13":
                        BirthareaL.Text = GovernoratesOfEgypt[6];
                        break;
                    case "14":
                        BirthareaL.Text = GovernoratesOfEgypt[7];
                        break;
                    case "15":
                        BirthareaL.Text = GovernoratesOfEgypt[8];
                        break;
                    case "16":
                        BirthareaL.Text = GovernoratesOfEgypt[9];
                        break;
                    case "17":
                        BirthareaL.Text = GovernoratesOfEgypt[10];
                        break;
                    case "18":
                        BirthareaL.Text = GovernoratesOfEgypt[11];
                        break;
                    case "19":
                        BirthareaL.Text = GovernoratesOfEgypt[12];
                        break;
                    case "21":
                        BirthareaL.Text = GovernoratesOfEgypt[13];
                        break;
                    case "22":
                        BirthareaL.Text = GovernoratesOfEgypt[14];
                        break;
                    case "23":
                        BirthareaL.Text = GovernoratesOfEgypt[15];
                        break;
                    case "24":
                        BirthareaL.Text = GovernoratesOfEgypt[16];
                        break;
                    case "25":
                        BirthareaL.Text = GovernoratesOfEgypt[17];
                        break;
                    case "26":
                        BirthareaL.Text = GovernoratesOfEgypt[18];
                        break;
                    case "27":
                        BirthareaL.Text = GovernoratesOfEgypt[19];
                        break;
                    case "28":
                        BirthareaL.Text = GovernoratesOfEgypt[20];
                        break;
                    case "29":
                        BirthareaL.Text = GovernoratesOfEgypt[21];
                        break;
                    case "31":
                        BirthareaL.Text = GovernoratesOfEgypt[22];
                        break;
                    case "32":
                        BirthareaL.Text = GovernoratesOfEgypt[23];
                        break;
                    case "33":
                        BirthareaL.Text = GovernoratesOfEgypt[24];
                        break;
                    case "34":
                        BirthareaL.Text = GovernoratesOfEgypt[25];
                        break;
                    case "35":
                        BirthareaL.Text = GovernoratesOfEgypt[26];
                        break;
                    default:
                        _ = MessageBox.Show("Please enter a valid National ID and try again...", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
                //------------------------------------------------------------------
                //Gender -----------------------------------------------------------
                Gender = NationalID.Text.Substring(12, 1);
                int GenderNum = int.Parse(Gender);
                GenderL.Text = GenderNum % 2 != 0 ? "Male" : "Female";
            }
        }

        private void NationalID_Click(object sender, EventArgs e)
        {
            if (NationalID.Text == "National ID")
            {
                NationalID.Text = "";
            }
        }
    }
}
