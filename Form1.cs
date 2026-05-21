using System;
using System.IO;
using System.Windows.Forms;

namespace LR26_WORKING
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Подарунковий сертифікат");
            comboBox1.Items.Add("Листівка-запрошення");
            comboBox1.Items.Add("Рахунок-фактура");
            comboBox1.Items.Add("Функціональне резюме");
            comboBox1.Items.Add("Діловий лист");

            comboBox1.SelectedIndex = 0;
        }

        private string CreateDocumentText()
        {
            return
                "Шаблон: " + comboBox1.Text + "\n\n" +
                "Прізвище: " + txtSurname.Text + "\n" +
                "Ім'я: " + txtName.Text + "\n" +
                "Компанія: " + txtCompany.Text + "\n" +
                "Телефон: " + txtPhone.Text + "\n" +
                "Email: " + txtEmail.Text + "\n";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Type wordType =
                    Type.GetTypeFromProgID("Word.Application");

                if (wordType == null)
                {
                    MessageBox.Show(
                        "Microsoft Word не встановлено."
                    );
                    return;
                }

                object wordObj =
                    Activator.CreateInstance(wordType);

                dynamic wordApp = wordObj;

                wordApp.Visible = true;

                dynamic document =
                    wordApp.Documents.Add();

                string text =
                    CreateDocumentText();

                for (int i = 1; i <= 10; i++)
                {
                    document.Content.InsertAfter(
                        "ВІЗИТНА КАРТКА №" + i + "\n" +
                        text +
                        "\n-------------------------\n"
                    );
                }

                SaveFileDialog save =
                    new SaveFileDialog();

                save.Filter =
                    "Word Document (*.docx)|*.docx";

                save.FileName =
                    "Візитки.docx";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    document.SaveAs2(
                        save.FileName
                    );

                    MessageBox.Show(
                        "Word документ створено."
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message
                );
            }
        }

        private void btnPreview_Click(
            object sender,
            EventArgs e
        )
        {
            MessageBox.Show(
                "Перегляд шаблону:\n" +
                comboBox1.Text
            );
        }

        private void btnSave_Click(
            object sender,
            EventArgs e
        )
        {
            SaveFileDialog save =
                new SaveFileDialog();

            save.Filter =
                "Text File (*.txt)|*.txt";

            save.FileName =
                "Готовий_документ.txt";

            if (save.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(
                    save.FileName,
                    CreateDocumentText()
                );

                MessageBox.Show(
                    "Документ збережено."
                );
            }
        }

        private void btnReplace_Click(
            object sender,
            EventArgs e
        )
        {
            txtCompany.Text =
                txtCompany.Text.Replace(
                    "старий",
                    "новий"
                );

            MessageBox.Show(
                "Пошук і заміну виконано."
            );
        }
    }
}
