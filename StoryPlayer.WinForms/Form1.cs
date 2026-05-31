using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using StoryEngine.Core.Engine;
using StoryEngine.Core.Model;
using StoryEngine.Core.Persistence;

namespace StoryPlayer.WinForms
{
    public class MainPlayerForm : Form
    {
        private GameEngine? _engine;
        private string _tempExtractPath;
        private string _currentZipPath = string.Empty;

        private MenuStrip _menuStrip = null!;
        private FlowLayoutPanel _hudPanel = null!;
        private Panel _storyPanel = null!;
        private RichTextBox _storyTextBox = null!;
        private FlowLayoutPanel _decisionsPanel = null!;

        public MainPlayerForm()
        {
            SetupCustomComponents();
            _tempExtractPath = Path.Combine(Path.GetTempPath(), "StoryPlayer_ActiveStory_" + Guid.NewGuid().ToString("N"));
        }

        private void SetupCustomComponents()
        {
            this.Text = "Cititor de Povești Interactive";
            this.Size = new Size(1080, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(24, 24, 24);

            _menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Fișier");

            var openItem = new ToolStripMenuItem("Deschide Poveste (.zip)...", null, OpenStory_Click);
            var saveItem = new ToolStripMenuItem("Salvează Progresul...", null, SaveProgress_Click);
            var loadItem = new ToolStripMenuItem("Încarcă Progresul...", null, LoadProgress_Click);
            var exitItem = new ToolStripMenuItem("Ieșire", null, (s, e) => this.Close());

            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { openItem, saveItem, loadItem, new ToolStripSeparator(), exitItem });
            _menuStrip.Items.Add(fileMenu);
            this.MainMenuStrip = _menuStrip;
            this.Controls.Add(_menuStrip);

            _menuStrip.BackColor = Color.FromArgb(35, 35, 35);
            _menuStrip.ForeColor = Color.White;

            _hudPanel = new FlowLayoutPanel
            {
                Size = new Size(400, 50),

                

                Location = new Point(310, 600),

                BackColor = Color.FromArgb(40, 42, 54),
                ForeColor = Color.White,
                Padding = new Padding(15, 10, 15, 10),
                AutoScroll = true
            };
            this.Controls.Add(_hudPanel);

            _storyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackgroundImageLayout = ImageLayout.Stretch,
                BackColor = Color.FromArgb(24, 24, 24)
            };
            this.Controls.Add(_storyPanel);

            _storyTextBox = new RichTextBox
            {
                Location = new Point(50, 20),
                Size = new Size(900, 360),
                ReadOnly = true,
                BackColor = Color.FromArgb(33, 33, 33),
                ForeColor = Color.FromArgb(240, 240, 240),
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(20)
            };
            _storyPanel.Controls.Add(_storyTextBox);

            _decisionsPanel = new FlowLayoutPanel
            {
                Location = new Point(50, 400),
                Size = new Size(900, 220),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            _storyPanel.Controls.Add(_decisionsPanel);
        }

        private void OpenStory_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Pachete Poveste (*.zip)|*.zip";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _currentZipPath = ofd.FileName;
                        var storyDef = StoryPersistenceManager.LoadStoryFromZip(_currentZipPath, _tempExtractPath);
                        _engine = new GameEngine(storyDef);
                        this.Text = $"Poveste: {storyDef.Title}";
                        RenderCurrentState();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Eroare la încărcarea poveștii: {ex.Message}", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveProgress_Click(object? sender, EventArgs e)
        {
            if (_engine == null) return;
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Salvare Joc (*.json)|*.json" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try { StoryPersistenceManager.SaveProgress(sfd.FileName, _engine.State); } catch { }
                }
            }
        }

        private void LoadProgress_Click(object? sender, EventArgs e)
        {
            if (_engine == null) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Salvare Joc (*.json)|*.json" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var loadedState = StoryPersistenceManager.LoadProgress(ofd.FileName);
                        _engine.State.CurrentBlockId = loadedState.CurrentBlockId;
                        _engine.State.Properties = loadedState.Properties;
                        RenderCurrentState();
                    }
                    catch { }
                }
            }
        }

        private void RenderCurrentState()
        {
            if (_engine == null) return;
            var currentBlock = _engine.GetCurrentBlock();

            _hudPanel.Controls.Clear();
            foreach (var prop in _engine.Story.Properties.Where(p => p.VisibleInHud).OrderBy(p => p.HudOrder))
            {
                int currentVal = _engine.State.Properties.ContainsKey(prop.Key) ? _engine.State.Properties[prop.Key] : 0;

                Label lbl = new Label
                {
                    Text = $"📊 {prop.HudLabel}: {currentVal}",
                    AutoSize = true,
                    Margin = new Padding(12, 5, 12, 5),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(80, 250, 123)
                };
                _hudPanel.Controls.Add(lbl);
            }

            _storyTextBox.Text = currentBlock.Text;
            _decisionsPanel.Controls.Clear();

            if (currentBlock.IsEnding)
            {
                _decisionsPanel.Controls.Add(new Label
                {
                    Text = "✨ --- SFÂRȘITUL AVENTURII --- ✨",
                    ForeColor = Color.Gold,
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    AutoSize = true,
                    Margin = new Padding(0, 20, 0, 0)
                });
            }
            else
            {
                foreach (var decision in _engine.GetAvailableDecisions(currentBlock))
                {
                    Button btn = new Button
                    {
                        Text = "  " + decision.Text,
                        Size = new Size(850, 42),
                        Tag = decision,
                        BackColor = Color.FromArgb(52, 54, 66),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Cursor = Cursors.Hand
                    };

                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(98, 114, 164);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 71, 90);

                    
                    btn.Click += (s, ev) => {
                        try
                        {
                            _engine.ExecuteDecision(decision);
                            RenderCurrentState();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Atenție! Această opțiune nu a putut fi executată. Cel mai probabil nu are un ID de destinație valid setat în Editor!\n\nDetalii eroare: {ex.Message}", "Eroare Legătură Narativă", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    };

                    _decisionsPanel.Controls.Add(btn);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try { if (Directory.Exists(_tempExtractPath)) Directory.Delete(_tempExtractPath, true); } catch { }
        }
    }
}
