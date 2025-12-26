/*using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnAnalyze_Click(object sender, EventArgs e)
    {
        string text = txtInput.Text;

        Task.Run(() =>
        {
            int sentences = text.Count(c => c == '.' || c == '!' || c == '?');
            int questionSentences = text.Count(c => c == '?');
            int exclamationSentences = text.Count(c => c == '!');
            int characters = text.Length;
            int words = text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

            string report = $"Речень: {sentences}\nСлов: {words}\nСимволів: {characters}\n" +
                            $"Питальних речень: {questionSentences}\nОкличних: {exclamationSentences}";

            if (chkDisplay.Checked)
            {
                this.Invoke(() => txtReport.Text = report);
            }

            if (chkSaveFile.Checked)
            {
                File.WriteAllText("report.txt", report);
            }
        });
    }
}



CancellationTokenSource cts;

private void btnAnalyze_Click(object sender, EventArgs e)
{
    cts = new CancellationTokenSource();
    var token = cts.Token;

    Task.Run(() =>
    {
        for (int i = 0; i < 100; i++)
        {
            if (token.IsCancellationRequested) return;
        }
    }, token);
}

private void btnStop_Click(object sender, EventArgs e)
{
    cts?.Cancel();
}

string report = "";
if (chkSentences.Checked) report += $"Речень: {sentences}\n";
if (chkWords.Checked) report += $"Слів: {words}\n";
if (chkCharacters.Checked) report += $"Символів: {characters}\n";


private void btnMoveFiles_Click(object sender, EventArgs e)
{
    string source = txtSource.Text;
    string dest = txtDest.Text;

    Task.Run(() =>
    {
        foreach (var file in Directory.GetFiles(source))
        {
            string fileName = Path.GetFileName(file);
            string destFile = Path.Combine(dest, fileName);

            if (!File.Exists(destFile))
            {
                File.Copy(file, destFile);
            }
        }
    });
}



List<string> reportList = new List<string>();

foreach (var file in Directory.GetFiles(source))
{
    string fileName = Path.GetFileName(file);
    string destFile = Path.Combine(dest, fileName);

    if (!File.Exists(destFile))
    {
        File.Copy(file, destFile);
        reportList.Add($"Файл {fileName} скопійовано");
    }
    else
    {
        reportList.Add($"Файл {fileName} пропущено (дубль)");
    }
}


File.WriteAllLines("file_report.txt", reportList);
*/