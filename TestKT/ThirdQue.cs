namespace TestTK;
public partial class ThirdQue : Form
{
    private TextBox var = new TextBox();
    public ThirdQue()
    {
        Label question = new Label
        {
            Text = "What's psengx name?",
            AutoSize = true,
            Location = new Point(20, 20)
        };

        var.Size = new Size(100, 50);
        var.Location = new Point(20, 50);

        Button answer = new Button
        {
            Text = "Answer",
            Size = new Size(100, 50),
            Location = new Point(20, 100),
            BackColor = Color.SpringGreen
        };
        answer.Click += Answer;

        Controls.AddRange([question, var, answer]);
    }
    private void Answer(object? sender, EventArgs eventArgs)
    {
        Close();
    }
    public string GetAnswer(object? sender, EventArgs eventArgs)
    {
        return var.Text;
    }
}