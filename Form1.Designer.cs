namespace Pizza_Project_ByC_
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.gpSize = new System.Windows.Forms.GroupBox();
            this.rbMeduim = new System.Windows.Forms.RadioButton();
            this.rbLarg = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.ckGreenPappers = new System.Windows.Forms.CheckBox();
            this.ckOlives = new System.Windows.Forms.CheckBox();
            this.ckOnion = new System.Windows.Forms.CheckBox();
            this.ckTomatoes = new System.Windows.Forms.CheckBox();
            this.ckMushrooms = new System.Windows.Forms.CheckBox();
            this.ckExtraChees = new System.Windows.Forms.CheckBox();
            this.gbCrustType = new System.Windows.Forms.GroupBox();
            this.rbThinkCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.gbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.Label();
            this.txtToppings = new System.Windows.Forms.Label();
            this.txtCrustType = new System.Windows.Forms.Label();
            this.txtWhereToEat = new System.Windows.Forms.Label();
            this.lpTotalPrice = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.PtnResetForm = new System.Windows.Forms.Button();
            this.gpSize.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gbCrustType.SuspendLayout();
            this.gbWhereToEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(240, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(603, 79);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make Your Pizza";
            // 
            // gpSize
            // 
            this.gpSize.Controls.Add(this.rbMeduim);
            this.gpSize.Controls.Add(this.rbLarg);
            this.gpSize.Controls.Add(this.rbSmall);
            this.gpSize.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpSize.Location = new System.Drawing.Point(42, 189);
            this.gpSize.Name = "gpSize";
            this.gpSize.Size = new System.Drawing.Size(158, 196);
            this.gpSize.TabIndex = 1;
            this.gpSize.TabStop = false;
            this.gpSize.Text = "Size";
            this.gpSize.Enter += new System.EventHandler(this.gpSize_Enter);
            // 
            // rbMeduim
            // 
            this.rbMeduim.AutoSize = true;
            this.rbMeduim.Location = new System.Drawing.Point(34, 85);
            this.rbMeduim.Name = "rbMeduim";
            this.rbMeduim.Size = new System.Drawing.Size(70, 20);
            this.rbMeduim.TabIndex = 4;
            this.rbMeduim.Text = "Meduim";
            this.rbMeduim.UseVisualStyleBackColor = true;
            this.rbMeduim.CheckedChanged += new System.EventHandler(this.rpMeduim_CheckedChanged);
            // 
            // rbLarg
            // 
            this.rbLarg.AutoSize = true;
            this.rbLarg.Location = new System.Drawing.Point(34, 133);
            this.rbLarg.Name = "rbLarg";
            this.rbLarg.Size = new System.Drawing.Size(50, 20);
            this.rbLarg.TabIndex = 3;
            this.rbLarg.Text = "Larg";
            this.rbLarg.UseVisualStyleBackColor = true;
            this.rbLarg.CheckedChanged += new System.EventHandler(this.rpLarg_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(34, 34);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(57, 20);
            this.rbSmall.TabIndex = 2;
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rpSmall_CheckedChanged);
            // 
            // gbToppings
            // 
            this.gbToppings.Controls.Add(this.ckGreenPappers);
            this.gbToppings.Controls.Add(this.ckOlives);
            this.gbToppings.Controls.Add(this.ckOnion);
            this.gbToppings.Controls.Add(this.ckTomatoes);
            this.gbToppings.Controls.Add(this.ckMushrooms);
            this.gbToppings.Controls.Add(this.ckExtraChees);
            this.gbToppings.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbToppings.Location = new System.Drawing.Point(357, 189);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(346, 196);
            this.gbToppings.TabIndex = 5;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "Toppings";
            // 
            // ckGreenPappers
            // 
            this.ckGreenPappers.AutoSize = true;
            this.ckGreenPappers.Location = new System.Drawing.Point(162, 133);
            this.ckGreenPappers.Name = "ckGreenPappers";
            this.ckGreenPappers.Size = new System.Drawing.Size(110, 20);
            this.ckGreenPappers.TabIndex = 10;
            this.ckGreenPappers.Text = "Green Pappers";
            this.ckGreenPappers.UseVisualStyleBackColor = false;
            this.ckGreenPappers.CheckedChanged += new System.EventHandler(this.ckGreenPappers_CheckedChanged);
            // 
            // ckOlives
            // 
            this.ckOlives.AutoSize = true;
            this.ckOlives.Location = new System.Drawing.Point(162, 84);
            this.ckOlives.Name = "ckOlives";
            this.ckOlives.Size = new System.Drawing.Size(60, 20);
            this.ckOlives.TabIndex = 9;
            this.ckOlives.Text = "Olives";
            this.ckOlives.UseVisualStyleBackColor = true;
            this.ckOlives.CheckedChanged += new System.EventHandler(this.ckOlives_CheckedChanged);
            // 
            // ckOnion
            // 
            this.ckOnion.AutoSize = true;
            this.ckOnion.Location = new System.Drawing.Point(162, 35);
            this.ckOnion.Name = "ckOnion";
            this.ckOnion.Size = new System.Drawing.Size(59, 20);
            this.ckOnion.TabIndex = 8;
            this.ckOnion.Text = "Onion";
            this.ckOnion.UseVisualStyleBackColor = true;
            this.ckOnion.CheckedChanged += new System.EventHandler(this.ckOnion_CheckedChanged);
            // 
            // ckTomatoes
            // 
            this.ckTomatoes.AutoSize = true;
            this.ckTomatoes.Location = new System.Drawing.Point(34, 133);
            this.ckTomatoes.Name = "ckTomatoes";
            this.ckTomatoes.Size = new System.Drawing.Size(83, 20);
            this.ckTomatoes.TabIndex = 7;
            this.ckTomatoes.Text = "Tomatoes";
            this.ckTomatoes.UseVisualStyleBackColor = true;
            this.ckTomatoes.CheckedChanged += new System.EventHandler(this.ckTomatoes_CheckedChanged);
            // 
            // ckMushrooms
            // 
            this.ckMushrooms.AutoSize = true;
            this.ckMushrooms.Location = new System.Drawing.Point(34, 84);
            this.ckMushrooms.Name = "ckMushrooms";
            this.ckMushrooms.Size = new System.Drawing.Size(92, 20);
            this.ckMushrooms.TabIndex = 6;
            this.ckMushrooms.Text = "Mushrooms";
            this.ckMushrooms.UseVisualStyleBackColor = true;
            this.ckMushrooms.CheckedChanged += new System.EventHandler(this.ckMushrooms_CheckedChanged);
            // 
            // ckExtraChees
            // 
            this.ckExtraChees.AutoSize = true;
            this.ckExtraChees.Location = new System.Drawing.Point(34, 35);
            this.ckExtraChees.Name = "ckExtraChees";
            this.ckExtraChees.Size = new System.Drawing.Size(94, 20);
            this.ckExtraChees.TabIndex = 5;
            this.ckExtraChees.Text = "Extra Chees";
            this.ckExtraChees.UseVisualStyleBackColor = true;
            this.ckExtraChees.CheckedChanged += new System.EventHandler(this.ckExtraChees_CheckedChanged);
            // 
            // gbCrustType
            // 
            this.gbCrustType.Controls.Add(this.rbThinkCrust);
            this.gbCrustType.Controls.Add(this.rbThinCrust);
            this.gbCrustType.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCrustType.Location = new System.Drawing.Point(42, 436);
            this.gbCrustType.Name = "gbCrustType";
            this.gbCrustType.Size = new System.Drawing.Size(158, 165);
            this.gbCrustType.TabIndex = 5;
            this.gbCrustType.TabStop = false;
            this.gbCrustType.Text = "Crust Type";
            // 
            // rbThinkCrust
            // 
            this.rbThinkCrust.AutoSize = true;
            this.rbThinkCrust.Location = new System.Drawing.Point(34, 85);
            this.rbThinkCrust.Name = "rbThinkCrust";
            this.rbThinkCrust.Size = new System.Drawing.Size(90, 20);
            this.rbThinkCrust.TabIndex = 4;
            this.rbThinkCrust.Text = "Think Crust";
            this.rbThinkCrust.UseVisualStyleBackColor = true;
            this.rbThinkCrust.CheckedChanged += new System.EventHandler(this.rbThinkCrust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Location = new System.Drawing.Point(34, 34);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rbThinCrust.Size = new System.Drawing.Size(84, 20);
            this.rbThinCrust.TabIndex = 2;
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // gbWhereToEat
            // 
            this.gbWhereToEat.Controls.Add(this.rbTakeOut);
            this.gbWhereToEat.Controls.Add(this.rbEatIn);
            this.gbWhereToEat.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbWhereToEat.Location = new System.Drawing.Point(405, 436);
            this.gbWhereToEat.Name = "gbWhereToEat";
            this.gbWhereToEat.Size = new System.Drawing.Size(259, 80);
            this.gbWhereToEat.TabIndex = 6;
            this.gbWhereToEat.TabStop = false;
            this.gbWhereToEat.Text = "Where To Eat";
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Location = new System.Drawing.Point(131, 34);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(77, 20);
            this.rbTakeOut.TabIndex = 4;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Checked = true;
            this.rbEatIn.Location = new System.Drawing.Point(22, 34);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.rbEatIn.Size = new System.Drawing.Size(58, 20);
            this.rbEatIn.TabIndex = 2;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(846, 209);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Order Summary";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(858, 244);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Size :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(858, 281);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Toppings :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(858, 357);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Crust Type :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(858, 383);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Where To Eat :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(846, 449);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 16);
            this.label7.TabIndex = 12;
            this.label7.Text = "Total Price :";
            // 
            // txtSize
            // 
            this.txtSize.AutoSize = true;
            this.txtSize.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSize.Location = new System.Drawing.Point(916, 244);
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(39, 16);
            this.txtSize.TabIndex = 13;
            this.txtSize.Text = "Small";
            // 
            // txtToppings
            // 
            this.txtToppings.AutoSize = true;
            this.txtToppings.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToppings.Location = new System.Drawing.Point(888, 308);
            this.txtToppings.Name = "txtToppings";
            this.txtToppings.Size = new System.Drawing.Size(78, 16);
            this.txtToppings.TabIndex = 14;
            this.txtToppings.Text = "No Toppings";
            // 
            // txtCrustType
            // 
            this.txtCrustType.AutoSize = true;
            this.txtCrustType.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCrustType.Location = new System.Drawing.Point(964, 357);
            this.txtCrustType.Name = "txtCrustType";
            this.txtCrustType.Size = new System.Drawing.Size(66, 16);
            this.txtCrustType.TabIndex = 15;
            this.txtCrustType.Text = "Thin Crust";
            // 
            // txtWhereToEat
            // 
            this.txtWhereToEat.AutoSize = true;
            this.txtWhereToEat.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWhereToEat.Location = new System.Drawing.Point(926, 412);
            this.txtWhereToEat.Name = "txtWhereToEat";
            this.txtWhereToEat.Size = new System.Drawing.Size(40, 16);
            this.txtWhereToEat.TabIndex = 16;
            this.txtWhereToEat.Text = "Eat In";
            // 
            // lpTotalPrice
            // 
            this.lpTotalPrice.AutoSize = true;
            this.lpTotalPrice.Font = new System.Drawing.Font("Montserrat", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lpTotalPrice.ForeColor = System.Drawing.Color.Green;
            this.lpTotalPrice.Location = new System.Drawing.Point(975, 465);
            this.lpTotalPrice.Name = "lpTotalPrice";
            this.lpTotalPrice.Size = new System.Drawing.Size(65, 75);
            this.lpTotalPrice.TabIndex = 17;
            this.lpTotalPrice.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Montserrat", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Green;
            this.label8.Location = new System.Drawing.Point(926, 465);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 75);
            this.label8.TabIndex = 18;
            this.label8.Text = "$";
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.Location = new System.Drawing.Point(357, 575);
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.Size = new System.Drawing.Size(138, 47);
            this.btnOrderPizza.TabIndex = 19;
            this.btnOrderPizza.Text = "Order Pizza";
            this.btnOrderPizza.UseVisualStyleBackColor = true;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // PtnResetForm
            // 
            this.PtnResetForm.Location = new System.Drawing.Point(586, 575);
            this.PtnResetForm.Name = "PtnResetForm";
            this.PtnResetForm.Size = new System.Drawing.Size(138, 47);
            this.PtnResetForm.TabIndex = 20;
            this.PtnResetForm.Text = "Reset Form";
            this.PtnResetForm.UseVisualStyleBackColor = true;
            this.PtnResetForm.Click += new System.EventHandler(this.PtnResetForm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1303, 672);
            this.Controls.Add(this.PtnResetForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.lpTotalPrice);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtWhereToEat);
            this.Controls.Add(this.txtCrustType);
            this.Controls.Add(this.txtToppings);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gbWhereToEat);
            this.Controls.Add(this.gbCrustType);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gpSize);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gpSize.ResumeLayout(false);
            this.gpSize.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gbCrustType.ResumeLayout(false);
            this.gbCrustType.PerformLayout();
            this.gbWhereToEat.ResumeLayout(false);
            this.gbWhereToEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpSize;
        private System.Windows.Forms.RadioButton rbMeduim;
        private System.Windows.Forms.RadioButton rbLarg;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.CheckBox ckExtraChees;
        private System.Windows.Forms.CheckBox ckMushrooms;
        private System.Windows.Forms.CheckBox ckTomatoes;
        private System.Windows.Forms.CheckBox ckGreenPappers;
        private System.Windows.Forms.CheckBox ckOlives;
        private System.Windows.Forms.CheckBox ckOnion;
        private System.Windows.Forms.GroupBox gbCrustType;
        private System.Windows.Forms.RadioButton rbThinkCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.GroupBox gbWhereToEat;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label txtSize;
        private System.Windows.Forms.Label txtToppings;
        private System.Windows.Forms.Label txtCrustType;
        private System.Windows.Forms.Label txtWhereToEat;
        private System.Windows.Forms.Label lpTotalPrice;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button PtnResetForm;
    }
}

