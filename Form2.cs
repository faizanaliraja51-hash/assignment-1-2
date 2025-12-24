using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public void SetData(string name, string username, string email, string age,
                            string gender, string occupation, List<string> skills, Image profileImage)
        {
            UpdateName(name);
            UpdateUserName(username);
            UpdateEmail(email);
            UpdateAge(age);
            UpdateGender(gender);
            UpdateOccupation(occupation);
            UpdateSkills(skills);
            UpdateProfileImage(profileImage);
        }

        public void UpdateName(string name)
        {
            if (lblName.InvokeRequired)
                lblName.Invoke(new Action(() => lblName.Text = name));
            else
                lblName.Text = name;
        }



        public void UpdateUserName(string username)
        {
            if (lblUser.InvokeRequired)
                lblUser.Invoke(new Action(() => lblUser.Text = username));
            else
                lblUser.Text = username;
        }

        public void UpdateEmail(string email)
        {
            if (lblEmail.InvokeRequired)
                lblEmail.Invoke(new Action(() => lblEmail.Text = email));
            else
                lblEmail.Text = email;
        }

        public void UpdateAge(string age)
        {
            if (lblAge.InvokeRequired)
                lblAge.Invoke(new Action(() => lblAge.Text = age));
            else
                lblAge.Text = age;
        }

        public void UpdateGender(string gender)
        {
            if (lblGender.InvokeRequired)
                lblGender.Invoke(new Action(() => lblGender.Text = gender));
            else
                lblGender.Text = gender;
        }

        public void UpdateOccupation(string occupation)
        {
            if (lblOCC.InvokeRequired)
                lblOCC.Invoke(new Action(() => lblOCC.Text = occupation));
            else
                lblOCC.Text = occupation;
        }

        public void UpdateSkills(List<string> skills)
        {
            string skillsText = skills != null && skills.Count > 0 ? string.Join(", ", skills) : "No skills";

            if (lblskilll.InvokeRequired)
                lblskilll.Invoke(new Action(() => lblskilll.Text = skillsText));
            else
                lblskilll.Text = skillsText;
        }

        public void UpdateProfileImage(Image img)
        {
            if (pictureBox1.InvokeRequired)
                pictureBox1.Invoke(new Action(() =>
                {
                    pictureBox1.Image = img;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }));
            else
            {
                pictureBox1.Image = img;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
           
        }
    }
}