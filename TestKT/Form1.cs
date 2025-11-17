using TestTK;

namespace TestKT;
public partial class Form1 : Form
{
    // создаю необходимые элементы формы в виде полей
    private static FirstQue question1 = new FirstQue();
    private static SecondQue question2 = new SecondQue();
    private static ThirdQue question3 = new ThirdQue();
    private Button question1_Button, question2_Button, question3_Button, resultButton;
    public Form1()
    {
        CreateButtons();
        ApplyStyles();
        InitializeComponent();
    }
    private void CreateButtons() // создаю, настраиваю и добавляю в форму кнопки
    {
        question1_Button = new Button
        {
            Size = new Size(200, 100),
            Location = new Point(20, 20),
            Text = "First question",
            
        };
        question1_Button.Click += CallFirst;

        question2_Button = new Button
        {
            Size = new Size(200, 100),
            Location = new Point(20, 150),
            Text = "Second question",
        };
        question2_Button.Click += CallSecond;

        question3_Button = new Button
        {
            Size = new Size(200, 100),
            Location = new Point(20, 280),
            Text = "Third question"
        };
        question3_Button.Click += CallThird;

        resultButton = new Button
        {
            Size = new Size(200, 100),
            Location = new Point(400, 150),
            Text = "Check result"
        };
        resultButton.Click += CheckResult;

        Controls.AddRange([question1_Button, question2_Button, question3_Button, resultButton]);
    }
    private void ApplyStyles() // стилизую форму
    {
        BackColor = Color.PeachPuff;
        question1_Button.BackColor = Color.HotPink;
        question2_Button.BackColor = Color.SkyBlue;
        question3_Button.BackColor = Color.MediumPurple;
        resultButton.BackColor = Color.SpringGreen;
    }
    // прописываю методы для кнопок-вызовов форм с вопросами
    private void CallFirst(object? sender, EventArgs eventArgs)
    {
        question1.ShowDialog();
    }

    private void CallSecond(object? sender, EventArgs eventArgs)
    {
        question2.ShowDialog();
    }

    private void CallThird(object? sender, EventArgs eventArgs)
    {
        question3.ShowDialog();
    }
    private void CheckResult(object? sender, EventArgs eventArgs) // обработчик ответов с выводом результата by MessageBox
    {
        int score = 0;
        if (question1.GetAnswer(sender, eventArgs) == CorrectAnswers.FirstAnswer) 
            score++;
        if (question2.GetAnswer(sender, eventArgs).SequenceEqual(CorrectAnswers.SecondAnswer)) // SequenceEqual поэлементно сравнивает элементы списков
            score++;
        if (question3.GetAnswer(sender, eventArgs).ToLower() == CorrectAnswers.ThirdAnswer) 
            score++;
        MessageBox.Show($"Your result: {score}/3");
    }
}
