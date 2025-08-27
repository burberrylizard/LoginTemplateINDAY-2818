namespace LoginTemplateINDAY_2818
{
    public partial class Form1 : Form
    {
        //global var for checking username
        const string username = "admin";
        //global var for checking password
        const string password = "2818";
        //Global bar for checking login attempts
        int attemptCounter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, EventArgs e)
        {
            while (attemptCounter >= 3)
            {
                login.Visible = false;
                attemptCounter--;
            }
            string usernameValue = usernameTb.Text;
            string passwordValue = passwordTb.Text;
            if (usernameValue == username && passwordValue == password)
            {
                messageLbl.Visible = true;
                messageLbl.Text = "User is authenticated";
                attemptCounter = 0;
            }
            else
            {
                attemptCounter++;
                messageLbl.Visible = true;
                messageLbl.Text = "User is not authenticated, " + attemptCounter + " attempts made";
            }

        }

        private void messageLbl_Click(object sender, EventArgs e)
        {

        }
    }
}
