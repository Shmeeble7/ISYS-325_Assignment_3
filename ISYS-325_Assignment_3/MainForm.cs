namespace ISYS_325_Assignment_3
{
    public partial class MainForm : Form
    {
        List<int> deck = new List<int> {0,1,2,3,4,5,6,7,8,9,10,
                                        11,12,13,14,15,16,17,18,
                                        19,20,21,22,23,24,25,26,
                                        27,28,29,30,31,32,33,34,
                                        35,36,37,38,39,40,41,42,
                                        43,44,45,46,47,48,49,50,51 };
        int[] hand = new int[5];
        int drawIndex;
        int cardID;
        Random drawRange = new Random();
        String filePath;
        String[] fileLines;
        StreamWriter fileWriter;
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Shown(object sender, EventArgs e) 
        {
            btnDeal.PerformClick();
        }

        private void btnDeal_Click(object sender, EventArgs e)
        {
            if (!chkKeep1.Checked)
            {
                if(pctCard1.Image != null && pctCard1.Tag is int) 
                {
                    deck.Add((int)pctCard1.Tag);
                }

                drawIndex = drawRange.Next(deck.Count);
                cardID = deck[drawIndex];
                pctCard1.Image = imgCards.Images[cardID.ToString()];
                pctCard1.Tag = cardID;
                deck.RemoveAt(drawIndex);

                hand[0] = cardID;
            }
            if (!chkKeep2.Checked)
            {
                if (pctCard2.Image != null && pctCard2.Tag is int)
                {
                    deck.Add((int)pctCard2.Tag);
                }
                drawIndex = drawRange.Next(deck.Count);
                cardID = deck[drawIndex];
                pctCard2.Image = imgCards.Images[cardID.ToString()];
                pctCard2.Tag = cardID;
                deck.RemoveAt(drawIndex);

                hand[1] = cardID;
            }
            if (!chkKeep3.Checked)
            {
                if (pctCard3.Image != null && pctCard3.Tag is int)
                {
                    deck.Add((int)pctCard3.Tag);
                }
                drawIndex = drawRange.Next(deck.Count);
                cardID = deck[drawIndex];
                pctCard3.Image = imgCards.Images[cardID.ToString()];
                pctCard3.Tag = cardID;
                deck.RemoveAt(drawIndex);

                hand[2] = cardID;
            }
            if (!chkKeep4.Checked)
            {
                if (pctCard4.Image != null && pctCard4.Tag is int)
                {
                    deck.Add((int)pctCard4.Tag);
                }
                drawIndex = drawRange.Next(deck.Count);
                cardID = deck[drawIndex];
                pctCard4.Image = imgCards.Images[cardID.ToString()];
                pctCard4.Tag = cardID;
                deck.RemoveAt(drawIndex);

                hand[3] = cardID;
            }
            if (!chkKeep5.Checked)
            {
                if (pctCard5.Image != null && pctCard5.Tag is int)
                {
                    deck.Add((int)pctCard5.Tag);
                }
                drawIndex = drawRange.Next(deck.Count);
                cardID = deck[drawIndex];
                pctCard5.Image = imgCards.Images[cardID.ToString()];
                pctCard5.Tag = cardID;
                deck.RemoveAt(drawIndex);

                hand[4] = cardID;
            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            sfdSaveHand.Filter = "Text Files (*.txt)|*.txt|All Files (*.*|*.*";

            if(sfdSaveHand.ShowDialog() == DialogResult.OK)
            {
                try 
                {
                    filePath = sfdSaveHand.FileName;
                    fileWriter = new StreamWriter(filePath);
                    for(int i = 0; i < 5; i++)
                    {
                        fileWriter.WriteLine(hand[i]);
                    }
                    
                    
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Error saving file: " + ex.Message);
                }
                finally
                {
                    fileWriter.Close();
                }
                

            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            ofdLoadHand.Filter = "Text Files (*.txt)|*.txt|All Files (*.*|*.*";
            ofdLoadHand.Title = "Select a file to load a hand from";

            if (ofdLoadHand.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    filePath = ofdLoadHand.FileName;
                    fileLines = File.ReadAllLines(filePath);

                    if (fileLines.Length < 5)
                    {
                        MessageBox.Show("The file must contain 5 card values.");
                        return;
                    }

                    int iterator = 0;
                    foreach(string file in fileLines)
                    {
                        hand[iterator] = int.Parse(file);
                        iterator++;
                    }

                    pctCard1.Image = imgCards.Images[hand[0].ToString()];
                    deck.Remove(hand[0]);

                    pctCard2.Image = imgCards.Images[hand[1].ToString()];
                    deck.Remove(hand[1]);

                    pctCard3.Image = imgCards.Images[hand[2].ToString()];
                    deck.Remove(hand[2]);

                    pctCard4.Image = imgCards.Images[hand[3].ToString()];
                    deck.Remove(hand[3]);

                    pctCard5.Image = imgCards.Images[hand[4].ToString()];
                    deck.Remove(hand[4]);

                }
                catch(Exception ex)
                {
                    MessageBox.Show("Error reading file: " + ex.Message);
                }

                



            }
        }

        private void pctCard1_Click(object sender, EventArgs e)
        {
            chkKeep1.Checked = !chkKeep1.Checked;
        }

        private void pctCard2_Click(object sender, EventArgs e)
        {
            chkKeep2.Checked = !chkKeep2.Checked;
        }

        private void pctCard3_Click(object sender, EventArgs e)
        {
            chkKeep3.Checked = !chkKeep3.Checked;
        }

        private void pctCard4_Click(object sender, EventArgs e)
        {
            chkKeep4.Checked = !chkKeep4.Checked;
        }

        private void pctCard5_Click(object sender, EventArgs e)
        {
            chkKeep5.Checked = !chkKeep5.Checked;
        }
    }
}
