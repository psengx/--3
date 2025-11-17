namespace TestKT;

public partial class FirstQue : Form
{
    private RadioButton var1 = new() { Text = "16"};
    private RadioButton var2 = new() { Text = "17"};
    private RadioButton var3 = new() { Text = "18"};
    public FirstQue()
    {
        Label question = new Label
        {
            Text = "How old is psengx?",
            AutoSize = true,
            Location = new Point(20, 20)
        };

        GroupBox groupBox = new GroupBox
        {
            Text = "Choose age:",
            AutoSize = true,
            Location = new Point(20, 60)
        };

        Button answer = new Button
        {
            Text = "Answer",
            Size = new Size(100, 50),
            Location = new Point(20, 175),
            BackColor = Color.SpringGreen
        };
        answer.Click += Answer;

        var1.Location = new Point(20, 20);
        var2.Location = new Point(20, 40);
        var3.Location = new Point(20, 60);

        Controls.AddRange([question, groupBox, answer]);
        groupBox.Controls.AddRange([var1, var2, var3]);
    }
    private void Answer(object? sender, EventArgs eventArgs) // метод для кнопки Answer
    {
        Close();
    }
    public string GetAnswer(object? sender, EventArgs eventArgs) // получение ответа для проверки
    {
        return var1.Checked ? var1.Text :
               var2.Checked ? var2.Text :
               var3.Checked ? var3.Text : "null";
    }
}