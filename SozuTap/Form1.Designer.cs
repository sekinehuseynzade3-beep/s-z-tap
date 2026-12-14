namespace SozuTap;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblWord = new Label();
        lblLives = new Label();
        txtLetter = new TextBox();
        btnCheck = new Button();
        SuspendLayout();
        // 
        // lblWord
        // 
        lblWord.AutoSize = true;
        lblWord.Font = new Font("Consolas", 28F, FontStyle.Regular, GraphicsUnit.Point);
        lblWord.Location = new Point(30, 30);
        lblWord.Name = "lblWord";
        lblWord.Size = new Size(250, 45);
        lblWord.TabIndex = 0;
        lblWord.Text = "_ _ _ _ _";
        // 
        // lblLives
        // 
        lblLives.AutoSize = true;
        lblLives.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblLives.Location = new Point(34, 118);
        lblLives.Name = "lblLives";
        lblLives.Size = new Size(95, 19);
        lblLives.TabIndex = 1;
        lblLives.Text = "Qalan can: 3";
        // 
        // txtLetter
        // 
        txtLetter.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
        txtLetter.Location = new Point(34, 158);
        txtLetter.MaxLength = 1;
        txtLetter.Name = "txtLetter";
        txtLetter.Size = new Size(63, 29);
        txtLetter.TabIndex = 2;
        txtLetter.TextAlign = HorizontalAlignment.Center;
        // 
        // btnCheck
        // 
        btnCheck.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnCheck.Location = new Point(121, 155);
        btnCheck.Name = "btnCheck";
        btnCheck.Size = new Size(101, 38);
        btnCheck.TabIndex = 3;
        btnCheck.Text = "Yoxla";
        btnCheck.UseVisualStyleBackColor = true;
        btnCheck.Click += btnCheck_Click;
        // 
        // Form1
        // 
        AcceptButton = btnCheck;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(401, 225);
        Controls.Add(btnCheck);
        Controls.Add(txtLetter);
        Controls.Add(lblLives);
        Controls.Add(lblWord);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sözü tap";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblWord;
    private Label lblLives;
    private TextBox txtLetter;
    private Button btnCheck;
}
