using System;
using System.Drawing;
using System.Windows.Forms;
using static CitaviMcp.AddOn.UiText;

namespace CitaviMcp.AddOn
{
    /// <summary>Plain text window for the user's note-taking rules, see <see cref="NoteRules"/>.</summary>
    internal sealed class NoteRulesDialog : Form
    {
        private readonly TextBox _text;
        private readonly string _original;
        private readonly Action<string> _save;

        internal NoteRulesDialog(string rules, Action<string> save)
        {
            _save = save;

            Text = "Citavi MCP — " + T("Note-Taking Rules");
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 500);
            MinimumSize = new Size(480, 340);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var help = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 10),
                Text = T("Write how Claude and other AI clients should take notes in Citavi: order, labels, language, what to check. They get this text when they connect, so a change applies to new conversations."),
            };

            _text = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Multiline = true,
                AcceptsReturn = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 0,
                Font = new Font(Font.FontFamily, Font.Size + 1.5f),
                Text = (rules ?? "").Replace("\n", "\r\n"),
            };
            _original = _text.Text;
            _text.KeyDown += (s, e) =>
            {
                if (!e.Control || e.KeyCode != Keys.A) return;
                _text.SelectAll();
                e.SuppressKeyPress = true;
            };

            var saveBtn = new Button { Text = T("Save"), AutoSize = true, MinimumSize = new Size(90, 28), Margin = new Padding(8, 0, 0, 0) };
            saveBtn.Click += (s, e) =>
            {
                if (TrySave()) DialogResult = DialogResult.OK;
            };
            var cancelBtn = new Button { Text = T("Cancel"), AutoSize = true, MinimumSize = new Size(90, 28), Margin = new Padding(8, 0, 0, 0), DialogResult = DialogResult.Cancel };

            var buttons = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Margin = new Padding(0, 12, 0, 0),
                WrapContents = false,
            };
            buttons.Controls.Add(cancelBtn);
            buttons.Controls.Add(saveBtn);

            layout.Controls.Add(help, 0, 0);
            layout.Controls.Add(_text, 0, 1);
            layout.Controls.Add(buttons, 0, 2);
            Controls.Add(layout);

            // No AcceptButton: Enter starts a new line.
            CancelButton = cancelBtn;
            Shown += (s, e) =>
            {
                _text.Select(_text.TextLength, 0);
                _text.Focus();
            };
            FormClosing += OnClosing;
        }

        public static void ShowFor(IWin32Window owner)
        {
            using (var dlg = new NoteRulesDialog(NoteRules.Read(), NoteRules.Save))
            {
                dlg.StartPosition = owner != null ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
                dlg.ShowDialog(owner);
            }
        }

        private void OnClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK || _text.Text == _original) return;
            var choice = MessageBox.Show(this, T("Save the changes?"), Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (choice == DialogResult.Cancel || (choice == DialogResult.Yes && !TrySave())) e.Cancel = true;
        }

        private bool TrySave()
        {
            try
            {
                _save(_text.Text);
                return true;
            }
            catch (Exception ex)
            {
                BridgeLog.Write("Note-taking rules not saved: " + ex);
                MessageBox.Show(this, T("The rules could not be saved:\n{0}", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
