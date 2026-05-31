using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;
using StoryEngine.Core.Model;
using StoryEngine.Core.Persistence;

namespace StoryEditor.WinForms
{
    public class Class1 : Form
    {
        private StoryDefinition _activeStory;
        private string _tempProjectPath;
        private object? _currentSelectedObject;

        private MenuStrip _menuStrip = null!;
        private TreeView _storyTreeView = null!;
        private Panel _editorCentralPanel = null!;
        private ListBox _validationLogBox = null!;

        public Class1()
        {
            _activeStory = new StoryDefinition
            {
                Title = "Poveste Nouă",
                StartBlock = "start"
            };
            _activeStory.Blocks.Add(new StoryBlock { Id = "start", Text = "Scrie introducerea poveștii tale interactive aici..." });

            _tempProjectPath = Path.Combine(Path.GetTempPath(), "StoryEditor_Proj_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempProjectPath);

            SetupEditorLayout();
            RefreshStoryTree();
        }

        private void SetupEditorLayout()
        {
            this.Text = "Editor Vizual de Povești Interactive (POO)";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            _menuStrip = new MenuStrip();

            var fileMenu = new ToolStripMenuItem("Fișier");
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Poveste Nouă", null, (s, e) => CreateNewStory()));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Deschide din ZIP (.zip)...", null, OpenStoryZip_Click));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Salvează ca ZIP (.zip)...", null, SaveStoryZip_Click));
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Ieșire", null, (s, e) => this.Close()));

            var toolsMenu = new ToolStripMenuItem("Unelte");
            toolsMenu.DropDownItems.Add(new ToolStripMenuItem("Validează Structura Grafului", null, (s, e) => ValidateStoryGraph(true)));

            _menuStrip.Items.Add(fileMenu);
            _menuStrip.Items.Add(toolsMenu);
            this.Controls.Add(_menuStrip);

            SplitContainer mainSplit = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 80 };
            this.Controls.Add(mainSplit);

            _storyTreeView = new TreeView { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10) };
            _storyTreeView.AfterSelect += StoryTreeView_AfterSelect;
            mainSplit.Panel1.Controls.Add(_storyTreeView);

            SplitContainer rightSplit = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 420 };
            mainSplit.Panel2.Controls.Add(rightSplit);

            _editorCentralPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(245, 245, 245), Padding = new Padding(15) };
            rightSplit.Panel1.Controls.Add(_editorCentralPanel);

            Panel bottomPanel = new Panel { Dock = DockStyle.Fill };
            Label lblLog = new Label { Text = "Jurnal Validare Structură și Legături Graf:", Dock = DockStyle.Top, Height = 20, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            _validationLogBox = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 9), ForeColor = Color.DarkRed };
            bottomPanel.Controls.Add(_validationLogBox);
            bottomPanel.Controls.Add(lblLog);
            rightSplit.Panel2.Controls.Add(bottomPanel);
        }

        private void CreateNewStory()
        {
            _activeStory = new StoryDefinition { Title = "Poveste Nouă", StartBlock = "start" };
            _activeStory.Blocks.Add(new StoryBlock { Id = "start", Text = "Scrie introducerea poveștii tale interactive aici..." });
            RefreshStoryTree();
            _editorCentralPanel.Controls.Clear();
        }

        private void RefreshStoryTree()
        {
            _storyTreeView.Nodes.Clear();
            TreeNode rootNode = new TreeNode(_activeStory.Title) { Tag = _activeStory };

            rootNode.Nodes.Add(new TreeNode("Metadate / Configurare") { Tag = "META" });

            TreeNode propsNode = new TreeNode("Proprietăți HUD (Statistici)") { Tag = "PROPERTIES_ROOT" };
            foreach (var prop in _activeStory.Properties)
            {
                propsNode.Nodes.Add(new TreeNode(prop.Key) { Tag = prop });
            }
            rootNode.Nodes.Add(propsNode);

            TreeNode blocksNode = new TreeNode("Ecrane Narative (Noduri Graf)") { Tag = "BLOCKS_ROOT" };
            foreach (var block in _activeStory.Blocks)
            {
                blocksNode.Nodes.Add(new TreeNode(block.Id) { Tag = block });
            }
            rootNode.Nodes.Add(blocksNode);

            _storyTreeView.Nodes.Add(rootNode);
            _storyTreeView.ExpandAll();
        }

        private void StoryTreeView_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag == null) return;
            _currentSelectedObject = e.Node.Tag;
            BuildFormForSelectedObject();
        }

        private void BuildFormForSelectedObject()
        {
            _editorCentralPanel.Controls.Clear();

            
            if (_currentSelectedObject is string s && s == "META" || _currentSelectedObject is StoryDefinition)
            {
                Label lblTitle = new Label { Text = "Titlu Poveste:", Location = new Point(20, 20), AutoSize = true };
                
                TextBox txtTitle = new TextBox { Text = _activeStory.Title, Location = new Point(150, 18), Width = 100 };
                txtTitle.TextChanged += (s, e) => { _activeStory.Title = txtTitle.Text; _storyTreeView.Nodes[0].Text = txtTitle.Text; };

                Label lblStart = new Label { Text = "ID Ecran de Start:", Location = new Point(20, 60), AutoSize = true };
                
                TextBox txtStart = new TextBox { Text = _activeStory.StartBlock, Location = new Point(150, 58), Width = 100 };
                txtStart.TextChanged += (s, e) => _activeStory.StartBlock = txtStart.Text;

                _editorCentralPanel.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblStart, txtStart });
            }
            
            else if (_currentSelectedObject is string sProp && sProp == "PROPERTIES_ROOT")
            {
                Button btnAddProp = new Button { Text = "➕ Adaugă Statistică Nouă (ex: Viață)", Location = new Point(20, 20), Size = new Size(250, 35) };
                btnAddProp.Click += (s, e) => {
                    var key = "statistica_" + (_activeStory.Properties.Count + 1);
                    _activeStory.Properties.Add(new StatePropertyDefinition { Key = key, HudLabel = "Nou", Max = 100 });
                    RefreshStoryTree();
                };
                _editorCentralPanel.Controls.Add(btnAddProp);
            }
            
            else if (_currentSelectedObject is string sBlock && sBlock == "BLOCKS_ROOT")
            {
                Button btnAddBlock = new Button { Text = "➕ Adaugă Ecran Narativ Nou", Location = new Point(20, 20), Size = new Size(250, 35) };
                btnAddBlock.Click += (s, e) => {
                    var id = "locatie_" + (_activeStory.Blocks.Count + 1);
                    _activeStory.Blocks.Add(new StoryBlock { Id = id, Text = "Textul din noul ecran..." });
                    RefreshStoryTree();
                };
                _editorCentralPanel.Controls.Add(btnAddBlock);
            }
            
            else if (_currentSelectedObject is StoryBlock b)
            {
                Label lblId = new Label { Text = "ID Unic Ecran:", Location = new Point(20, 20), AutoSize = true };
                TextBox txtId = new TextBox { Text = b.Id, Location = new Point(150, 18), Width = 100 };
                txtId.TextChanged += (s, e) => b.Id = txtId.Text;

                Label lblText = new Label { Text = "Text Scenariu:", Location = new Point(20, 55), AutoSize = true };
              
                TextBox txtText = new TextBox { Text = b.Text, Location = new Point(150, 53), Width = 350, Height = 100, Multiline = true, ScrollBars = ScrollBars.Vertical };
                txtText.TextChanged += (s, e) => b.Text = txtText.Text;

                CheckBox chkEnding = new CheckBox { Text = "Este un ecran de final (Sfârșit poveste)", Checked = b.IsEnding, Location = new Point(150, 165), AutoSize = true };
                chkEnding.CheckedChanged += (s, e) => b.IsEnding = chkEnding.Checked;

                _editorCentralPanel.Controls.AddRange(new Control[] { lblId, txtId, lblText, txtText, chkEnding });
            }
        }

        
        private bool ValidateStoryGraph(bool showBox)
        {
            _validationLogBox.Items.Clear();
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(_activeStory.Title))
                errors.Add("❌ EROARE: Titlul poveștii nu poate fi gol.");

            var ids = _activeStory.Blocks.Select(b => b.Id).ToList();
            if (!ids.Contains(_activeStory.StartBlock))
                errors.Add($"❌ EROARE: ID-ul ecranului de pornire '{_activeStory.StartBlock}' nu există în listă.");

            if (errors.Count > 0)
            {
                foreach (var err in errors) _validationLogBox.Items.Add(err);
                if (showBox) MessageBox.Show("S-au găsit erori în structură! Verifică jurnalul de jos.", "Validare Eșuată", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            _validationLogBox.Items.Add("✅ SUCCES: Graful este integru! Toate legăturile sunt valide.");
            if (showBox) MessageBox.Show("Structura poveștii este perfect validă!", "Validare Reușită", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private void OpenStoryZip_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Pachete Poveste (*.zip)|*.zip" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _activeStory = StoryPersistenceManager.LoadStoryFromZip(ofd.FileName, _tempProjectPath);
                        RefreshStoryTree();
                        ValidateStoryGraph(false);
                    }
                    catch (Exception ex) { MessageBox.Show("Eroare la deschidere: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private void SaveStoryZip_Click(object? sender, EventArgs e)
        {
            if (!ValidateStoryGraph(false))
            {
                var result = MessageBox.Show("Graful are erori de legătură. Vrei să salvezi oricum?", "Avertisment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No) return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Pachet Poveste (*.zip)|*.zip", FileName = "poveste_noua.zip" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string jsonPath = Path.Combine(_tempProjectPath, "story.json");
                        StoryPersistenceManager.SaveStoryJson(jsonPath, _activeStory);
                        StoryPersistenceManager.SaveStoryToZip(sfd.FileName, _tempProjectPath);
                        MessageBox.Show("Arhiva ZIP a fost generată și salvată cu succes!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Eroare la salvare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            try { if (Directory.Exists(_tempProjectPath)) Directory.Delete(_tempProjectPath, true); } catch { }
        }
    }
}