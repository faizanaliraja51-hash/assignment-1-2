using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_2
{
    public partial class Form1 : Form
    {
        bool isImageUploaded = false;
        Form2 previewForm;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            previewForm = new Form2();
            previewForm.Show();

            pictureBox1.Image = Image.FromFile(@"C:\Users\Taha\OneDrive\Desktop\profile.png");
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            isImageUploaded = true;

     
            List<Occupation> occupations = new List<Occupation>
            {
                new Occupation("Student"),
                new Occupation("Engineer"),
                new Occupation("Designer"),
                new Occupation("Teacher")
            };

            cmbUser.DataSource = occupations;
            cmbUser.DisplayMember = "Name";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isValid = true;

 
            lblName.Text = "";
            lblUser.Text = "";
            lblEmail.Text = "";
            lblAge.Text = "";
            lblGender.Text = "";
            lblImage.Text = "";

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblName.Text = "Please Enter Full name";
                lblName.ForeColor = Color.Red;
                isValid = false;
            }
                
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                lblUser.Text = "Please Enter User name";
                lblUser.ForeColor = Color.Red;
                isValid = false;
            }

      
            Regex reg = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!reg.IsMatch(txtEmail.Text))
            {
                lblEmail.Text = "Invalid email format";
                lblEmail.ForeColor = Color.Red;
                isValid = false;
            }


            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                lblAge.Text = "Age must be a number";
                lblAge.ForeColor = Color.Red;
                isValid = false;
            }
            else if (age < 13 || age > 100)
            {
                lblAge.Text = "Age must be 13-100";
                lblAge.ForeColor = Color.Red;
                isValid = false;
            }


            if (!isImageUploaded)
            {
                lblImage.Text = "Please upload an image";
                lblImage.ForeColor = Color.Red;
                isValid = false;
            }
            
            string gender = "";
            if (radioButton1.Checked)
            {
                gender = radioButton1.Text;
            }
            else if (radioButton2.Checked)
            {
                gender = radioButton2.Text;
            }
            else
            {
                lblGender.Text = "Please Select a Gender";
                lblGender.ForeColor = Color.Red;
                isValid = false;
            }

           
            if (isValid)
            {
                string name = txtName.Text;
                string username = txtUserName.Text;
                string email = txtEmail.Text;
                string ageStr = txtAge.Text;
                string occupation = cmbUser.Text;
                List<string> skills = listBox1.Items.Cast<string>().ToList();
                Image profileImage = pictureBox1.Image;

              
                previewForm.SetData(name, username, email, ageStr, gender, occupation, skills, profileImage);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog op = new OpenFileDialog();
                op.Filter = "Image Files|*.jpg;*.jpeg;*.png";

                if (op.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.ImageLocation = op.FileName;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    isImageUploaded = true;
                    lblImage.Text = "";

                    
                    if (previewForm != null)
                    {
                        previewForm.UpdateProfileImage(pictureBox1.Image);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
            }
        }

        private void BtnADD_Click(object sender, EventArgs e)
        {
            lblCheck.Text = "";

            if (!checkBox1.Checked && !checkBox2.Checked && !checkBox3.Checked)
            {
                lblCheck.Text = "Please ADD SKILL";
                lblCheck.ForeColor = Color.Red;
                return;
            }

          
            listBox1.Items.Clear();

            
            if (checkBox1.Checked)
            {
                listBox1.Items.Add(checkBox1.Text);
            }
            if (checkBox2.Checked)
            {
                listBox1.Items.Add(checkBox2.Text);
            }
            if (checkBox3.Checked)
            {
                listBox1.Items.Add(checkBox3.Text);
            }

           
            List<string> skills = listBox1.Items.Cast<string>().ToList();
            if (previewForm != null)
            {
                previewForm.UpdateSkills(skills);
            }
        }

        private void btnAddSkill_Click(object sender, EventArgs e)
        {
            string skillName = txtSkill.Text.Trim();

            if (string.IsNullOrEmpty(skillName))
            {
                MessageBox.Show("Please enter a skill.");
                return;
            }

            
            foreach (var item in listBox1.Items)
            {
                if (item.ToString().Equals(skillName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This skill already exists.");
                    return;
                }
            }

           
            listBox1.Items.Add(skillName);
            txtSkill.Clear();

        
            List<string> skills = listBox1.Items.Cast<string>().ToList();
            if (previewForm != null)
            {
                previewForm.UpdateSkills(skills);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
           
            txtName.Clear();
            txtUserName.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            txtSkill.Clear();

            
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            
            radioButton1.Checked = false;
            radioButton2.Checked = false;

            
            listBox1.Items.Clear();

          
            try
            {
                pictureBox1.Image = Image.FromFile(@"C:\Users\Taha\OneDrive\Desktop\profile.png");
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                isImageUploaded = true;
            }
            catch
            {
                pictureBox1.Image = null;
                isImageUploaded = false;
            }

         
            lblName.Text = "";
            lblUser.Text = "";
            lblEmail.Text = "";
            lblAge.Text = "";
            lblGender.Text = "";
            lblImage.Text = "";
            lblCheck.Text = "";

            if (previewForm != null)
            {
                previewForm.SetData("", "", "", "", "", "", new List<string>(), pictureBox1.Image);
            }
        }
    }

 

}