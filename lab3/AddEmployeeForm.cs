using System;
using System.Windows.Forms;

namespace lab3
{
    public partial class AddEmployeeForm : Form
    {
        public string Imie => txtImie.Text.Trim();
        public string Nazwisko => txtNazwisko.Text.Trim();
        public int Wiek => int.TryParse(txtWiek.Text.Trim(), out var v) ? v : 0;
        public string Stanowisko => comboStanowisko.SelectedItem?.ToString();

        private TextBox txtImie;
        private TextBox txtNazwisko;
        private TextBox txtWiek;
        private ComboBox comboStanowisko;
        private Button btnOk;
        private Button btnCancel;

        public AddEmployeeForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtImie = new TextBox();
            this.txtNazwisko = new TextBox();
            this.txtWiek = new TextBox();
            this.comboStanowisko = new ComboBox();
            this.btnOk = new Button();
            this.btnCancel = new Button();

            this.Text = "Dodaj pracownika";
            this.ClientSize = new System.Drawing.Size(320, 220);

            // Imie
            var lblImie = new Label() { Text = "Imię", Left = 10, Top = 15, Width = 80 };
            txtImie.Left = 100; txtImie.Top = 12; txtImie.Width = 200;
            // Nazwisko
            var lblNazwisko = new Label() { Text = "Nazwisko", Left = 10, Top = 50, Width = 80 };
            txtNazwisko.Left = 100; txtNazwisko.Top = 47; txtNazwisko.Width = 200;
            // Wiek
            var lblWiek = new Label() { Text = "Wiek", Left = 10, Top = 85, Width = 80 };
            txtWiek.Left = 100; txtWiek.Top = 82; txtWiek.Width = 200;
            // Stanowisko
            var lblStan = new Label() { Text = "Stanowisko", Left = 10, Top = 120, Width = 80 };
            comboStanowisko.Left = 100; comboStanowisko.Top = 117; comboStanowisko.Width = 200;
            comboStanowisko.DropDownStyle = ComboBoxStyle.DropDownList;
            comboStanowisko.Items.AddRange(new string[] { "Laborant", "Prezes", "Księgowy"});
            comboStanowisko.SelectedIndex = 0;

            // Buttons
            btnOk.Text = "Zatwierdź"; btnOk.Left = 100; btnOk.Top = 160; btnOk.Width = 90;
            btnOk.DialogResult = DialogResult.OK;
            btnCancel.Text = "Anuluj"; btnCancel.Left = 210; btnCancel.Top = 160; btnCancel.Width = 90;
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(lblImie);
            this.Controls.Add(txtImie);
            this.Controls.Add(lblNazwisko);
            this.Controls.Add(txtNazwisko);
            this.Controls.Add(lblWiek);
            this.Controls.Add(txtWiek);
            this.Controls.Add(lblStan);
            this.Controls.Add(comboStanowisko);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }

    // Osoba class moved here for serialization
    public class Osoba
    {
        public int ID { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Stanowisko { get; set; }

        public Osoba() { }
    }
}
