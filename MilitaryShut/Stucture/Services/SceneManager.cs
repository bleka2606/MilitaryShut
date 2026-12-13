using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MilitaryShut.Stucture.Services
{
    public static class SceneManager
    {
        private static Form currentForm;
        private static Stack<Form> history = new Stack<Form>();

        public static void OpenForm(Form nextForm)
        {
            if (currentForm != null)
            {
                currentForm.FormClosed -= OnFormClosed;
                currentForm.Hide();
                history.Push(currentForm);
            }

            currentForm = nextForm;
            currentForm.FormClosed += OnFormClosed;
            currentForm.Show();
        }

        public static void GoBack()
        {
            if (history.Count == 0) return;

            currentForm.FormClosed -= OnFormClosed;
            currentForm.Close();
            currentForm.Dispose();

            currentForm = history.Pop();
            currentForm.FormClosed += OnFormClosed;
            currentForm.Show();
        }

        public static void GoToMainMenu()
        {
            if (history.Count == 0) return;

            if (currentForm != null)
            {
                currentForm.FormClosed -= OnFormClosed;
                currentForm.Close();
                currentForm.Dispose();
            }

            while (history.Count > 1)
            {
                Form old = history.Pop();
                old.FormClosed -= OnFormClosed;
                old.Close();
                old.Dispose();
            }

            currentForm = history.Pop();
            currentForm.FormClosed += OnFormClosed;
            currentForm.Show();
        }

        private static void OnFormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
