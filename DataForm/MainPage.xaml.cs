using System;
using Microsoft.Maui.Controls;
using DataForm.Classes;
//using Xamarin.Forms;
using SQLite;
//using Android.Locations;
//using static Java.Util.Jar.Attributes;
namespace DataForm
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            using (var conn = new SQLiteConnection(Constants.DatabasePath))
            {
                conn.CreateTable<Student>();
            }
        }
        private void Save_Clicked(object sender, EventArgs e)
        {
            Student student = new Student
            {
                Name = nameEntry.Text,
                Lastname = lastnameEntry.Text,
                Email = emailEntry.Text,
                Phone = phoneEntry.Text,
                Address = addressEntry.Text,
                Grade = gradePicker.SelectedItem?.ToString() ?? ""
            };

            using (SQLiteConnection conn = new SQLiteConnection(Constants.DatabasePath))
            {
                conn.CreateTable<Student>();
                int g = conn.Insert(student);
                if (g == 1)
                { Lbl1.Text = "Done"; }
                else
                { Lbl1.Text = "error"; }
            }

        }

    }

}
