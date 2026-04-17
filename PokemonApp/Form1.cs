using System;
using System.Windows.Forms;
// NOTE: You must add a reference to the PokeAPI C# project in your solution.
// Also install Newtonsoft.Json via NuGet.
using PokeApiNet; // from the downloaded API project

namespace PokemonApp
{
    public partial class Form1 : Form
    {
        private PokeApiClient _pokeClient = new PokeApiClient();

        public Form1()
        {
            InitializeComponent();
        }

        // ── UI Controls (add these in the Designer or manually) ──────────────
        // txtSpecies   : TextBox  – user types a Pokémon name/number
        // btnSearch     : Button   – triggers the lookup
        // lblName       : Label
        // lblHappiness  : Label
        // lblCaptureRate: Label
        // lblHabitat    : Label
        // lblGrowthRate : Label
        // lblFlavorText : Label  (can be a multiline label / RichTextBox)
        // lblEggGroup   : Label
        // lblError      : Label  (red, for validation messages)

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            // ── Input validation ─────────────────────────────────────────────
            lblError.Text = string.Empty;
            string input = txtSpecies.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(input))
            {
                lblError.Text = "Please enter a Pokémon species name or number.";
                return;
            }

            // Only letters, digits, and hyphens are valid for Pokémon names/IDs
            foreach (char c in input)
            {
                if (!char.IsLetterOrDigit(c) && c != '-')
                {
                    lblError.Text = "Invalid input. Use letters, numbers, or hyphens only.";
                    return;
                }
            }

            btnSearch.Enabled = false;
            ClearLabels();

            try
            {
                // ── Fetch the PokemonSpecies object ──────────────────────────
                PokemonSpecies species = await _pokeClient.GetResourceAsync<PokemonSpecies>(input);

                // Name
                lblName.Text = "Name: " + CapitalizeFirst(species.Name);

                // Base happiness
                lblHappiness.Text = "Base Happiness: " + species.BaseHappiness.ToString();

                // Capture rate
                lblCaptureRate.Text = "Capture Rate: " + species.CaptureRate.ToString();

                // Habitat (can be null for some species)
                lblHabitat.Text = "Habitat: " +
                    (species.Habitat != null ? CapitalizeFirst(species.Habitat.Name) : "Unknown");

                // Growth rate
                lblGrowthRate.Text = "Growth Rate: " + CapitalizeFirst(species.GrowthRate.Name);

                // Flavor text – grab the first English entry
                string flavorText = "None";
                foreach (var entry in species.FlavorTextEntries)
                {
                    if (entry.Language.Name == "en")
                    {
                        // Game text uses special whitespace/newline chars – normalize them
                        flavorText = entry.FlavorText
                            .Replace("\n", " ")
                            .Replace("\f", " ")
                            .Replace("\r", " ");
                        break;
                    }
                }
                lblFlavorText.Text = "Flavor Text: " + flavorText;

                // Egg group – grab the first one
                string eggGroup = species.EggGroups.Count > 0
                    ? CapitalizeFirst(species.EggGroups[0].Name)
                    : "None";
                lblEggGroup.Text = "Egg Group: " + eggGroup;
            }
            catch (Exception ex)
            {
                lblError.Text = "Pokémon not found. Check your spelling and try again.";
                // Uncomment to see the raw error during development:
                // MessageBox.Show(ex.Message);
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        private void ClearLabels()
        {
            lblName.Text        = "Name: ";
            lblHappiness.Text   = "Base Happiness: ";
            lblCaptureRate.Text = "Capture Rate: ";
            lblHabitat.Text     = "Habitat: ";
            lblGrowthRate.Text  = "Growth Rate: ";
            lblFlavorText.Text  = "Flavor Text: ";
            lblEggGroup.Text    = "Egg Group: ";
        }

        private string CapitalizeFirst(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpper(s[0]) + s.Substring(1);
        }
    }
}
