namespace ISYS_325_Assignment_3
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnDeal = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            chkKeep1 = new CheckBox();
            chkKeep2 = new CheckBox();
            chkKeep3 = new CheckBox();
            chkKeep4 = new CheckBox();
            chkKeep5 = new CheckBox();
            imgCards = new ImageList(components);
            pctCard1 = new PictureBox();
            pctCard2 = new PictureBox();
            pctCard3 = new PictureBox();
            pctCard4 = new PictureBox();
            pctCard5 = new PictureBox();
            ofdLoadHand = new OpenFileDialog();
            sfdSaveHand = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)pctCard1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctCard2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctCard3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctCard4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctCard5).BeginInit();
            SuspendLayout();
            // 
            // btnDeal
            // 
            btnDeal.Location = new Point(61, 41);
            btnDeal.Name = "btnDeal";
            btnDeal.Size = new Size(125, 54);
            btnDeal.TabIndex = 0;
            btnDeal.Text = "Deal";
            btnDeal.UseVisualStyleBackColor = true;
            btnDeal.Click += btnDeal_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(660, 41);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(101, 54);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save Hand";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(804, 41);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(107, 54);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load Hand";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // chkKeep1
            // 
            chkKeep1.AutoSize = true;
            chkKeep1.Location = new Point(89, 198);
            chkKeep1.Name = "chkKeep1";
            chkKeep1.Size = new Size(61, 19);
            chkKeep1.TabIndex = 3;
            chkKeep1.Text = "Keep 1";
            chkKeep1.UseVisualStyleBackColor = true;
            // 
            // chkKeep2
            // 
            chkKeep2.AutoSize = true;
            chkKeep2.Location = new Point(259, 198);
            chkKeep2.Name = "chkKeep2";
            chkKeep2.Size = new Size(61, 19);
            chkKeep2.TabIndex = 4;
            chkKeep2.Text = "Keep 2";
            chkKeep2.UseVisualStyleBackColor = true;
            // 
            // chkKeep3
            // 
            chkKeep3.AutoSize = true;
            chkKeep3.Location = new Point(430, 198);
            chkKeep3.Name = "chkKeep3";
            chkKeep3.Size = new Size(61, 19);
            chkKeep3.TabIndex = 5;
            chkKeep3.Text = "Keep 3";
            chkKeep3.UseVisualStyleBackColor = true;
            // 
            // chkKeep4
            // 
            chkKeep4.AutoSize = true;
            chkKeep4.Location = new Point(605, 198);
            chkKeep4.Name = "chkKeep4";
            chkKeep4.Size = new Size(61, 19);
            chkKeep4.TabIndex = 6;
            chkKeep4.Text = "Keep 4";
            chkKeep4.UseVisualStyleBackColor = true;
            // 
            // chkKeep5
            // 
            chkKeep5.AutoSize = true;
            chkKeep5.Location = new Point(762, 198);
            chkKeep5.Name = "chkKeep5";
            chkKeep5.Size = new Size(61, 19);
            chkKeep5.TabIndex = 7;
            chkKeep5.Text = "Keep 5";
            chkKeep5.UseVisualStyleBackColor = true;
            // 
            // imgCards
            // 
            imgCards.ColorDepth = ColorDepth.Depth32Bit;
            imgCards.ImageStream = (ImageListStreamer)resources.GetObject("imgCards.ImageStream");
            imgCards.TransparentColor = Color.Transparent;
            imgCards.Images.SetKeyName(0, "0");
            imgCards.Images.SetKeyName(1, "1");
            imgCards.Images.SetKeyName(2, "2");
            imgCards.Images.SetKeyName(3, "3");
            imgCards.Images.SetKeyName(4, "4");
            imgCards.Images.SetKeyName(5, "5");
            imgCards.Images.SetKeyName(6, "6");
            imgCards.Images.SetKeyName(7, "7");
            imgCards.Images.SetKeyName(8, "8");
            imgCards.Images.SetKeyName(9, "9");
            imgCards.Images.SetKeyName(10, "10");
            imgCards.Images.SetKeyName(11, "11");
            imgCards.Images.SetKeyName(12, "12");
            imgCards.Images.SetKeyName(13, "13");
            imgCards.Images.SetKeyName(14, "14");
            imgCards.Images.SetKeyName(15, "15");
            imgCards.Images.SetKeyName(16, "16");
            imgCards.Images.SetKeyName(17, "17");
            imgCards.Images.SetKeyName(18, "18");
            imgCards.Images.SetKeyName(19, "19");
            imgCards.Images.SetKeyName(20, "20");
            imgCards.Images.SetKeyName(21, "21");
            imgCards.Images.SetKeyName(22, "22");
            imgCards.Images.SetKeyName(23, "23");
            imgCards.Images.SetKeyName(24, "24");
            imgCards.Images.SetKeyName(25, "25");
            imgCards.Images.SetKeyName(26, "26");
            imgCards.Images.SetKeyName(27, "27");
            imgCards.Images.SetKeyName(28, "28");
            imgCards.Images.SetKeyName(29, "29");
            imgCards.Images.SetKeyName(30, "30");
            imgCards.Images.SetKeyName(31, "31");
            imgCards.Images.SetKeyName(32, "32");
            imgCards.Images.SetKeyName(33, "33");
            imgCards.Images.SetKeyName(34, "34");
            imgCards.Images.SetKeyName(35, "35");
            imgCards.Images.SetKeyName(36, "36");
            imgCards.Images.SetKeyName(37, "37");
            imgCards.Images.SetKeyName(38, "38");
            imgCards.Images.SetKeyName(39, "39");
            imgCards.Images.SetKeyName(40, "40");
            imgCards.Images.SetKeyName(41, "41");
            imgCards.Images.SetKeyName(42, "42");
            imgCards.Images.SetKeyName(43, "43");
            imgCards.Images.SetKeyName(44, "44");
            imgCards.Images.SetKeyName(45, "45");
            imgCards.Images.SetKeyName(46, "46");
            imgCards.Images.SetKeyName(47, "47");
            imgCards.Images.SetKeyName(48, "48");
            imgCards.Images.SetKeyName(49, "49");
            imgCards.Images.SetKeyName(50, "50");
            imgCards.Images.SetKeyName(51, "51");
            // 
            // pctCard1
            // 
            pctCard1.BackgroundImageLayout = ImageLayout.Center;
            pctCard1.BorderStyle = BorderStyle.FixedSingle;
            pctCard1.Location = new Point(61, 240);
            pctCard1.Name = "pctCard1";
            pctCard1.Size = new Size(125, 185);
            pctCard1.TabIndex = 8;
            pctCard1.TabStop = false;
            pctCard1.Click += pctCard1_Click;
            // 
            // pctCard2
            // 
            pctCard2.BackgroundImageLayout = ImageLayout.Center;
            pctCard2.BorderStyle = BorderStyle.FixedSingle;
            pctCard2.Location = new Point(228, 240);
            pctCard2.Name = "pctCard2";
            pctCard2.Size = new Size(125, 185);
            pctCard2.TabIndex = 9;
            pctCard2.TabStop = false;
            pctCard2.Click += pctCard2_Click;
            // 
            // pctCard3
            // 
            pctCard3.BackgroundImageLayout = ImageLayout.Center;
            pctCard3.BorderStyle = BorderStyle.FixedSingle;
            pctCard3.Location = new Point(394, 240);
            pctCard3.Name = "pctCard3";
            pctCard3.Size = new Size(125, 185);
            pctCard3.TabIndex = 10;
            pctCard3.TabStop = false;
            pctCard3.Click += pctCard3_Click;
            // 
            // pctCard4
            // 
            pctCard4.BackgroundImageLayout = ImageLayout.Center;
            pctCard4.BorderStyle = BorderStyle.FixedSingle;
            pctCard4.Location = new Point(570, 240);
            pctCard4.Name = "pctCard4";
            pctCard4.Size = new Size(125, 185);
            pctCard4.TabIndex = 11;
            pctCard4.TabStop = false;
            pctCard4.Click += pctCard4_Click;
            // 
            // pctCard5
            // 
            pctCard5.BackgroundImageLayout = ImageLayout.Center;
            pctCard5.BorderStyle = BorderStyle.FixedSingle;
            pctCard5.Location = new Point(739, 240);
            pctCard5.Name = "pctCard5";
            pctCard5.Size = new Size(125, 185);
            pctCard5.TabIndex = 12;
            pctCard5.TabStop = false;
            pctCard5.Click += pctCard5_Click;
            // 
            // ofdLoadHand
            // 
            ofdLoadHand.DefaultExt = "txt";
            ofdLoadHand.InitialDirectory = "C:\\Users\\Ian\\source\\repos\\ISYS-325_Assignment_3\\ISYS-325_Assignment_3";
            // 
            // sfdSaveHand
            // 
            sfdSaveHand.DefaultExt = "txt";
            sfdSaveHand.InitialDirectory = "C:\\Users\\Ian\\source\\repos\\ISYS-325_Assignment_3\\ISYS-325_Assignment_3";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 515);
            Controls.Add(pctCard5);
            Controls.Add(pctCard4);
            Controls.Add(pctCard3);
            Controls.Add(pctCard2);
            Controls.Add(pctCard1);
            Controls.Add(chkKeep5);
            Controls.Add(chkKeep4);
            Controls.Add(chkKeep3);
            Controls.Add(chkKeep2);
            Controls.Add(chkKeep1);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnDeal);
            Name = "MainForm";
            Text = "Poker Hand Simulation";
            Shown += MainForm_Shown;
            ((System.ComponentModel.ISupportInitialize)pctCard1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctCard2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctCard3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctCard4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctCard5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDeal;
        private Button btnSave;
        private Button btnLoad;
        private CheckBox chkKeep1;
        private CheckBox chkKeep2;
        private CheckBox chkKeep3;
        private CheckBox chkKeep4;
        private CheckBox chkKeep5;
        private ImageList imgCards;
        private PictureBox pctCard1;
        private PictureBox pctCard2;
        private PictureBox pctCard3;
        private PictureBox pctCard4;
        private PictureBox pctCard5;
        private OpenFileDialog ofdLoadHand;
        private SaveFileDialog sfdSaveHand;
    }
}
