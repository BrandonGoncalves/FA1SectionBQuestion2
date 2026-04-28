using System;
using System.Windows.Forms;

namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        CitizenProfile profile;
        string validationResult = " ";

        public Form1()
        {
            InitializeComponent();
        }

        // Loading the combo box with information
        private void Form1_Load(object sender, EventArgs e)
        {
            CitizenComboBox.Items.Add("Citizen");
            CitizenComboBox.Items.Add("Permanent Resident");
            CitizenComboBox.Items.Add("Visitor");

            CitizenComboBox.SelectedIndex = 0;
        }

        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void IDTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void CitizenComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Acquiring the input from the user
            string name = nameTextBox.Text;
            string id = IDTextBox.Text;
            string citizenship = CitizenComboBox.SelectedItem?.ToString();

            // Checks if the citizenship is left empty
            if (string.IsNullOrWhiteSpace(citizenship))
            {
                validLabel.Text = "Please select a citizenship status!";
                return;
            }

            // Checking if the fields are empty
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(id))
            {
                // Display an error message
                validLabel.Text = "Please enter all fields!";
                return;
            }

            // Creating a citizen object 
            CitizenProfile tempProfile = new CitizenProfile(name, id, citizenship);

            // Validating the ID
            validationResult = tempProfile.ValidateID();

            // If the validation shows invalid
            if (validationResult != "ID is valid.")
            {
                validLabel.Text = validationResult;
                return;
            }

            // Only assigns if valid profile
            profile = tempProfile;

            // Displaying the results
            validLabel.Text = validationResult;
        }

        private void validLabel_Click(object sender, EventArgs e)
        {

        }

        private void DigitalCitizenInfo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void generateProfileButton_Click(object sender, EventArgs e)
        {
            // Ensuring the validation was done
            if (profile == null)
            {
                validLabel.Text = "Please Validate your ID first!";
                return;
            }

            // Clearing the listbox
            DigitalCitizenInfo.Items.Clear();

            // Building each output line-by-line for the list
            DigitalCitizenInfo.Items.Add("Citizen Profile:");
            DigitalCitizenInfo.Items.Add($"Full Name: {profile.FullName}");
            DigitalCitizenInfo.Items.Add($"ID Number: {profile.IDNumber}");
            DigitalCitizenInfo.Items.Add($"Age: {profile.Age}");
            DigitalCitizenInfo.Items.Add($"Citizenship: {profile.CitizenshipStatus}");
            DigitalCitizenInfo.Items.Add($"Validation Result: {validationResult}");
            DigitalCitizenInfo.Items.Add($"Processed On: {DateTime.Now.ToString()}");

        }
    }

    // Creating the Citizen class
    public class CitizenProfile
    {

        // Declare the variables for the Citizen
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }

        // Set the constructor for the citizen
        public CitizenProfile(string name, string id, string citizenship)
        {
            FullName = name;
            IDNumber = id;
            CitizenshipStatus = citizenship;

            // Calculating the Age of the citizen
            Age = CalculateAge();
        }

        // Method to calculate the age from the User's inputted ID
        private int CalculateAge()
        {
            try
            {
                // Extracting the date from the ID number
                int year = int.Parse(IDNumber.Substring(0, 2));
                int month = int.Parse(IDNumber.Substring(2, 2));
                int day = int.Parse(IDNumber.Substring(4, 2));

                // Determine the full year
                int currentShort = DateTime.Now.Year % 100;
                int fullYear;

                if (year <= currentShort)
                {
                    fullYear = 2000 + year;
                }
                else
                {
                    fullYear = 1900 + year;
                }

                // Determining the Birthdate and putting it into Date format
                DateTime birthDate = new DateTime(fullYear, month, day);

                // Calculating the age of the Citizen
                int age = DateTime.Now.Year - birthDate.Year;

                if (DateTime.Now < birthDate.AddYears(age))
                {
                    age--;
                }

                return age;
            }
            catch
            {
                // If the ID format is wrong
                return 0;
            }
        }

        // Validating the ID 
        public string ValidateID()
        {
            // Check the length of the IDNumber
            if (IDNumber.Length != 13)
            {
                return "Invalid ID: Must be 13 Digits!";
            }

            // Validates that every single digit in the ID number is an actual digit
            foreach (char d in IDNumber)
            {
                if (!char.IsDigit(d))
                {
                    return "Invalid ID: Must contain only numbers!";
                }
            }

            // Validating the citizen age
            if (Age <= 0 || Age > 120)
            {
                return "Invalid ID: Age is not realistic!";
            }

            return "ID is valid.";
        }
    }
}