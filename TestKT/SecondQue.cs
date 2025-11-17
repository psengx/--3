namespace TestKT;
public partial class SecondQue : Form
{
    private CheckBox var1 = new() { Text = "C#" };
    private CheckBox var2 = new() { Text = "Python" };
    private CheckBox var3 = new() { Text = "English" };
    private CheckBox var4 = new() { Text = "TypeScript" };
    public SecondQue()
    {
        Label question = new Label();
        question.Text = "What languages does psengx know?";
        question.AutoSize = true;
        question.Location = new Point(20, 20);

        var1.Location = new Point(20, 40);
        var2.Location = new Point(20, 65);
        var3.Location = new Point(20, 90);
        var4.Location = new Point(20, 115);

        Button answer = new Button
        {
            Text = "Answer",
            Size = new Size(100, 50),
            Location = new Point(20, 140),
            BackColor = Color.SpringGreen
        }; 
        answer.Click += Answer;

        Controls.AddRange([question, var1, var2, var3, var4, answer]);
    }
    private void Answer(object? sender, EventArgs eventArgs)
    {   
        Close();
    }

    public List<string> GetAnswer(object? sender, EventArgs eventArgs)
    {
        List<string> answers = new List<string>();
        foreach (Control control in Controls) // перебираю все элементы формы
        {
            if (control is CheckBox checkBox && checkBox.Checked) // которые являются чекбоксами, так еще и checked
                answers.Add(control.Text);
        }
        return answers;
    }
}