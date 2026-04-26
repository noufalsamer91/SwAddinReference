using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SwAddinReference
{
    public partial class TaskPaneControl : UserControl
    {
        public TaskPaneControl()
        {
            InitializeComponent();

            // ElementHost doesn't forward keystrokes to hosted WPF controls, so route them manually.
            this.PreviewKeyDown += TaskPaneControl_PreviewKeyDown;
        }

        private void TaskPaneControl_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var box = Keyboard.FocusedElement as TextBox;
            if (box == null) return;

            if (e.Key == Key.Back)
            {
                int caret = box.CaretIndex;
                if (box.SelectionLength > 0)
                {
                    box.Text = box.Text.Remove(box.SelectionStart, box.SelectionLength);
                    box.CaretIndex = box.SelectionStart;
                }
                else if (caret > 0)
                {
                    box.Text = box.Text.Remove(caret - 1, 1);
                    box.CaretIndex = caret - 1;
                }
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Delete)
            {
                int caret = box.CaretIndex;
                if (box.SelectionLength > 0)
                {
                    box.Text = box.Text.Remove(box.SelectionStart, box.SelectionLength);
                    box.CaretIndex = box.SelectionStart;
                }
                else if (caret < box.Text.Length)
                {
                    box.Text = box.Text.Remove(caret, 1);
                    box.CaretIndex = caret;
                }
                e.Handled = true;
                return;
            }

            string ch = null;
            if (e.Key >= Key.D0 && e.Key <= Key.D9)
                ch = ((int)(e.Key - Key.D0)).ToString();
            else if (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
                ch = ((int)(e.Key - Key.NumPad0)).ToString();
            else if (e.Key == Key.OemPeriod || e.Key == Key.Decimal)
                ch = ".";
            else if (e.Key == Key.OemMinus || e.Key == Key.Subtract)
                ch = "-";

            if (ch == null) return;

            int caretIndex = box.CaretIndex;
            if (box.SelectionLength > 0)
            {
                box.Text = box.Text.Remove(box.SelectionStart, box.SelectionLength);
                caretIndex = box.SelectionStart;
            }
            box.Text = box.Text.Insert(caretIndex, ch);
            box.CaretIndex = caretIndex + ch.Length;
            e.Handled = true;
        }

        private void BtnResize_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SetStatus("Running...", Brushes.Gray);
                BtnResize.IsEnabled = false;

                double length = double.Parse(TxtLength.Text, CultureInfo.InvariantCulture);
                double width  = double.Parse(TxtWidth.Text,  CultureInfo.InvariantCulture);
                double height = double.Parse(TxtHeight.Text, CultureInfo.InvariantCulture);
                bool packAndGo = ChkPackAndGo.IsChecked == true;

                string result = BoxResizerService.Run(BoxAddIn.SwApp, length, width, height, packAndGo);
                SetStatus(result, Brushes.Green);
            }
            catch (Exception ex)
            {
                SetStatus("Error: " + ex.Message, Brushes.Red);
            }
            finally
            {
                BtnResize.IsEnabled = true;
            }
        }

        private void SetStatus(string message, Brush color)
        {
            TxtStatus.Text = message;
            TxtStatus.Foreground = color;
        }
    }
}
