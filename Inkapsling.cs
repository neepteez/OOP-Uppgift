namespace OOP_Uppgift
{
    public class Secret
    {

        private string password; //Privat fält

        public void SetPassword(string newPassword)
        {
            password = newPassword;

        }

        public bool CheckPassword(string input)
        {
            return input == password;

        }


    }
        







}
