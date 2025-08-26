using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BasicForm_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            InvalidLabel.Visible = false;
        }

        public void result()
        {
            listBox1.Items.Add("---MEETING SUBMISSION---");
            listBox1.Items.Add("SUBMITTER INFORMATION:");
            listBox1.Items.Add("Name: " + FNameBox.Text + " " + LNameBox.Text);
            listBox1.Items.Add("Age: " + AgeBoxUD.Value);
            listBox1.Items.Add("Email: " + ENameBox.Text);
            listBox1.Items.Add("Phone Number: " + PNumberBox.Text);
            listBox1.Items.Add("MEETING INFORMATION:");
            listBox1.Items.Add("The meeting is scheduled at " + MeetingDate_DTBox.Text);
            listBox1.Items.Add("with " + MeetingWith_CBox.Text + " for a " + MeetingType_CBox.Text);
            listBox1.Items.Add("Thank you for submitting. We will reach out to you soon for any confirmation.");
            listBox1.Items.Add("- - - - - - - - - -");

        }

        public void reset()
        {
            FNameBox.Clear();
            LNameBox.Clear();
            AgeBoxUD.Value = 0;
            ENameBox.Clear();
            PNumberBox.Clear();
            MeetingType_CBox.ResetText();
            MeetingWith_CBox.ResetText();
            MeetingDate_DTBox.Value = DateTime.Today;
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            int parsed = 0;
            //First Name
            if (string.IsNullOrWhiteSpace(FNameBox.Text))
            {
                FNameBox.BackColor = Color.Red;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else
            {
                FNameBox.BackColor = Color.White;
                InvalidLabel.Visible = false;
            }
            //Last Name
            if (string.IsNullOrWhiteSpace(LNameBox.Text))
            {
                LNameBox.BackColor = Color.Red;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else
            {
                LNameBox.BackColor = Color.White;
                InvalidLabel.Visible = false;
            }
            //Age
            if (AgeBoxUD.Value == 0)
            {
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            if (AgeBoxUD.Value >= 1 || AgeBoxUD.Maximum <= 16)
            {
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
                MessageBox.Show("It appears that you are not eligible to submit this application because of your age. \n" +
                    "If you believe that this is incorrect, please try again.");
            }
            else
            {
                InvalidLabel.Visible = false;
            }
            //Email
            if (string.IsNullOrWhiteSpace(ENameBox.Text))
            {
                ENameBox.BackColor = Color.Red;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            if ((!ENameBox.Text.Contains('@') || !ENameBox.Text.Contains('.')))
            {
                ENameBox.BackColor = Color.Orange;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else
            {
                ENameBox.BackColor = Color.White;
                InvalidLabel.Visible = false;
            }
            //Phone Number
            if (string.IsNullOrWhiteSpace(PNumberBox.Text))
            {
                PNumberBox.BackColor = Color.Red;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else if (!int.TryParse(PNumberBox.Text, out parsed))
            {
                PNumberBox.BackColor = Color.Orange;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else
            {
                PNumberBox.BackColor = Color.White;
                InvalidLabel.Visible = false;
            }
            //Meeting Type
            if (string.IsNullOrWhiteSpace(MeetingType_CBox.Text))
            {
                MeetingType_CBox.BackColor = Color.Red;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else
            {
                MeetingType_CBox.BackColor = Color.White;
                InvalidLabel.Visible = false;
            }
            //Meeting With
            if (string.IsNullOrWhiteSpace(MeetingWith_CBox.Text))
            {
                MeetingWith_CBox.BackColor = Color.Red;
                InvalidLabel.Visible = true;
                checkBox1.Checked = false;
            }
            else
            {
                MeetingWith_CBox.BackColor = Color.White;
                InvalidLabel.Visible = false;
            }
            //Checkbox
            if (checkBox1.Checked == false)
            {
                InvalidLabel.Visible = true;
            }
            else
            {
                result();
                reset();
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }
    }
}
