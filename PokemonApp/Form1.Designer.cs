// Form1.Designer.cs  –  Pokémon Species Lookup
// Paste this into your Designer file, or recreate the controls manually in the VS Designer.

namespace PokemonApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controls ─────────────────────────────────────────────────────────
        private System.Windows.Forms.Label      lblTitle;
        private System.Windows.Forms.Label      lblPrompt;
        private System.Windows.Forms.TextBox    txtSpecies;
        private System.Windows.Forms.Button     btnSearch;
        private System.Windows.Forms.Label      lblError;
        private System.Windows.Forms.Label      lblName;
        private System.Windows.Forms.Label      lblHappiness;
        private System.Windows.Forms.Label      lblCaptureRate;
        private System.Windows.Forms.Label      lblHabitat;
        private System.Windows.Forms.Label      lblGrowthRate;
        private System.Windows.Forms.Label      lblFlavorText;
        private System.Windows.Forms.Label      lblEggGroup;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle       = new System.Windows.Forms.Label();
            this.lblPrompt      = new System.Windows.Forms.Label();
            this.txtSpecies     = new System.Windows.Forms.TextBox();
            this.btnSearch      = new System.Windows.Forms.Button();
            this.lblError       = new System.Windows.Forms.Label();
            this.lblName        = new System.Windows.Forms.Label();
            this.lblHappiness   = new System.Windows.Forms.Label();
            this.lblCaptureRate = new System.Windows.Forms.Label();
            this.lblHabitat     = new System.Windows.Forms.Label();
            this.lblGrowthRate  = new System.Windows.Forms.Label();
            this.lblFlavorText  = new System.Windows.Forms.Label();
            this.lblEggGroup    = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location  = new System.Drawing.Point(20, 15);
            this.lblTitle.Text      = "Pokémon Species Lookup";

            // lblPrompt
            this.lblPrompt.AutoSize = true;
            this.lblPrompt.Location = new System.Drawing.Point(20, 60);
            this.lblPrompt.Text     = "Enter species name or number:";

            // txtSpecies
            this.txtSpecies.Location = new System.Drawing.Point(20, 80);
            this.txtSpecies.Size     = new System.Drawing.Size(200, 23);
            this.txtSpecies.MaxLength = 50;

            // btnSearch
            this.btnSearch.Location = new System.Drawing.Point(230, 79);
            this.btnSearch.Size     = new System.Drawing.Size(80, 25);
            this.btnSearch.Text     = "Search";
            this.btnSearch.Click   += new System.EventHandler(this.btnSearch_Click);

            // lblError
            this.lblError.AutoSize  = true;
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location  = new System.Drawing.Point(20, 110);
            this.lblError.Text      = "";

            int top = 135;
            int gap = 28;

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, top); top += gap;
            this.lblName.Text     = "Name: ";

            // lblHappiness
            this.lblHappiness.AutoSize = true;
            this.lblHappiness.Location = new System.Drawing.Point(20, top); top += gap;
            this.lblHappiness.Text     = "Base Happiness: ";

            // lblCaptureRate
            this.lblCaptureRate.AutoSize = true;
            this.lblCaptureRate.Location = new System.Drawing.Point(20, top); top += gap;
            this.lblCaptureRate.Text     = "Capture Rate: ";

            // lblHabitat
            this.lblHabitat.AutoSize = true;
            this.lblHabitat.Location = new System.Drawing.Point(20, top); top += gap;
            this.lblHabitat.Text     = "Habitat: ";

            // lblGrowthRate
            this.lblGrowthRate.AutoSize = true;
            this.lblGrowthRate.Location = new System.Drawing.Point(20, top); top += gap;
            this.lblGrowthRate.Text     = "Growth Rate: ";

            // lblFlavorText  (wider to fit long text)
            this.lblFlavorText.AutoSize  = false;
            this.lblFlavorText.Size      = new System.Drawing.Size(440, 50);
            this.lblFlavorText.Location  = new System.Drawing.Point(20, top); top += 58;
            this.lblFlavorText.Text      = "Flavor Text: ";

            // lblEggGroup
            this.lblEggGroup.AutoSize = true;
            this.lblEggGroup.Location = new System.Drawing.Point(20, top);
            this.lblEggGroup.Text     = "Egg Group: ";

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(500, top + 50);
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitle, lblPrompt, txtSpecies, btnSearch, lblError,
                lblName, lblHappiness, lblCaptureRate, lblHabitat,
                lblGrowthRate, lblFlavorText, lblEggGroup
            });
            this.Text = "Pokémon Species Lookup";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
