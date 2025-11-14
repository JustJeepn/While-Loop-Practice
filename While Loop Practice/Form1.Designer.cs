namespace While_Loop_Practice
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            startNumberLabel = new Label();
            endNumberLabel = new Label();
            startNumberTextBox = new TextBox();
            endNumberTextBox = new TextBox();
            showValuesButton = new Button();
            outputLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1, 9);
            label1.Name = "label1";
            label1.Size = new Size(506, 87);
            label1.TabIndex = 1;
            label1.Text = "Fun With Loops!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // startNumberLabel
            // 
            startNumberLabel.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            startNumberLabel.Location = new Point(1, 147);
            startNumberLabel.Name = "startNumberLabel";
            startNumberLabel.Size = new Size(334, 51);
            startNumberLabel.TabIndex = 2;
            startNumberLabel.Text = "Enter a starting number:";
            startNumberLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // endNumberLabel
            // 
            endNumberLabel.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            endNumberLabel.Location = new Point(1, 198);
            endNumberLabel.Name = "endNumberLabel";
            endNumberLabel.Size = new Size(334, 51);
            endNumberLabel.TabIndex = 3;
            endNumberLabel.Text = "Enter an ending number:";
            endNumberLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // startNumberTextBox
            // 
            startNumberTextBox.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            startNumberTextBox.Location = new Point(334, 154);
            startNumberTextBox.Name = "startNumberTextBox";
            startNumberTextBox.Size = new Size(115, 36);
            startNumberTextBox.TabIndex = 4;
            startNumberTextBox.TextChanged += startNumberTextBox_TextChanged;
            // 
            // endNumberTextBox
            // 
            endNumberTextBox.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            endNumberTextBox.Location = new Point(334, 205);
            endNumberTextBox.Name = "endNumberTextBox";
            endNumberTextBox.Size = new Size(115, 36);
            endNumberTextBox.TabIndex = 5;
            endNumberTextBox.TextChanged += endNumberTextBox_TextChanged;
            // 
            // showValuesButton
            // 
            showValuesButton.Location = new Point(334, 272);
            showValuesButton.Name = "showValuesButton";
            showValuesButton.Size = new Size(115, 29);
            showValuesButton.TabIndex = 6;
            showValuesButton.Text = "Show Values";
            showValuesButton.UseVisualStyleBackColor = true;
            showValuesButton.Click += showValuesButton_Click;
            // 
            // outputLabel
            // 
            outputLabel.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputLabel.ForeColor = Color.Red;
            outputLabel.Location = new Point(1, 317);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(200, 51);
            outputLabel.TabIndex = 7;
            outputLabel.Text = "label";
            outputLabel.TextAlign = ContentAlignment.MiddleCenter;
            outputLabel.Click += outputLabel_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 377);
            Controls.Add(outputLabel);
            Controls.Add(showValuesButton);
            Controls.Add(endNumberTextBox);
            Controls.Add(startNumberTextBox);
            Controls.Add(endNumberLabel);
            Controls.Add(startNumberLabel);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label startNumberLabel;
        private Label endNumberLabel;
        private TextBox startNumberTextBox;
        private TextBox endNumberTextBox;
        private Button showValuesButton;
        private Label outputLabel;
    }
}
