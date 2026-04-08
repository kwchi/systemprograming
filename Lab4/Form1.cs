using System.Drawing;
namespace AsyncProgrammingApp
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource? cts; 

        private Button buttonStart = null!;
        private Button buttonCancel = null!;
        private Label labelProgress = null!;
        private ProgressBar progressBar1 = null!;
        private RadioButton radioButton1 = null!;
        private RadioButton radioButton2 = null!;

        public Form1()
        {
            SetupUI();
            buttonCancel.Enabled = false; 
        }

        private void SetupUI()
        {
            this.Text = "Async Programming";
            this.Size = new Size(400, 200);

            buttonStart = new Button() { Text = "Start", Location = new Point(20, 20), Size = new Size(100, 30) };
            buttonCancel = new Button() { Text = "Cancel", Location = new Point(130, 20), Size = new Size(100, 30) };
            progressBar1 = new ProgressBar() { Location = new Point(20, 70), Size = new Size(210, 30), Maximum = 100 };
            labelProgress = new Label() { Text = "0", Location = new Point(20, 55), AutoSize = true };
            
            radioButton1 = new RadioButton() { Text = "radioButton1", Location = new Point(260, 20), AutoSize = true };
            radioButton2 = new RadioButton() { Text = "radioButton2", Location = new Point(260, 50), AutoSize = true };

            buttonStart.Click += buttonStart_Click;
            buttonCancel.Click += buttonCancel_Click;

            this.Controls.Add(buttonStart);
            this.Controls.Add(buttonCancel);
            this.Controls.Add(progressBar1);
            this.Controls.Add(labelProgress);
            this.Controls.Add(radioButton1);
            this.Controls.Add(radioButton2);
        }

        private async void buttonStart_Click(object? sender, EventArgs e)
        {
            IProgress<int> progress = new Progress<int>(percent =>
            {
                labelProgress.Text = percent.ToString();
                progressBar1.Value = percent;
            });

            cts = new CancellationTokenSource();

            buttonStart.Enabled = false;
            buttonCancel.Enabled = true;
            labelProgress.Text = "0";
            progressBar1.Value = 0;

            try
            {
                int result = await ProcessAsync(100, progress, cts.Token);
                labelProgress.Text = $"Готово! Результат: {result}";
            }
            catch (OperationCanceledException)
            {
                labelProgress.Text = "Скасовано!";
                progressBar1.Value = 0;
            }
            finally
            {
                buttonStart.Enabled = true;
                buttonCancel.Enabled = false;
                cts.Dispose();
                cts = null;
            }
        }

        private void buttonCancel_Click(object? sender, EventArgs e)
        {
            if (cts != null)
            {
                cts.Cancel(); 
            }
        }

        private Task<int> ProcessAsync(int count, IProgress<int> progress, CancellationToken token)
        {
            return Task.Run(() =>
            {
                int calculatedResult = 0;

                for (int i = 1; i <= count; i++)
                {
                    token.ThrowIfCancellationRequested();
                    Thread.Sleep(50); 
                    calculatedResult += i;
                    progress?.Report(i);
                }

                return calculatedResult;
            }, token); 
        }
    }
}