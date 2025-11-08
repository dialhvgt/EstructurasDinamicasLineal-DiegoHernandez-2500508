using System;
using System.Windows.Forms;

namespace EstructurasDinamicasLineal_DiegoHernandez_2500508
{
    public partial class MainForm : Form
    {
        private HistoryList<DocState> _history;
        private bool _isRestoringState;

        public MainForm()
        {
            InitializeComponent();
            InitializeHistory();
            UpdateButtons();
            UpdateStatus();
        }

        private void InitializeHistory()
        {
            _history = new HistoryList<DocState>(capacity: 50);
            // Estado inicial vacío
            _history.Push(new DocState { Text = txtEditor.Text });
        }

        private void btnSaveState_Click(object sender, EventArgs e)
        {
            SaveState();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            Undo();
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            Redo();
        }

        private void SaveState()
        {
            var currentText = txtEditor.Text;
            _history.Push(new DocState { Text = currentText });
            UpdateButtons();
            UpdateStatus();

            // Feedback visual
            lblStatus.Text = $"Estado guardado (Total: {_history.Count})";
        }

        private void Undo()
        {
            var state = _history.UndoOrDefault(new DocState { Text = string.Empty });
            RestoreState(state);
        }

        private void Redo()
        {
            var state = _history.RedoOrDefault(new DocState { Text = string.Empty });
            RestoreState(state);
        }

        private void RestoreState(DocState state)
        {
            _isRestoringState = true;
            txtEditor.Text = state.Text;
            _isRestoringState = false;
            UpdateButtons();
            UpdateStatus();
        }

        private void UpdateButtons()
        {
            btnUndo.Enabled = _history.CanUndo;
            btnRedo.Enabled = _history.CanRedo;

            // Cambiar colores según el estado
            btnUndo.BackColor = _history.CanUndo ? System.Drawing.Color.DodgerBlue : System.Drawing.Color.Gray;
            btnRedo.BackColor = _history.CanRedo ? System.Drawing.Color.DodgerBlue : System.Drawing.Color.Gray;
        }

        private void UpdateStatus()
        {
            string status = $"Estados: {_history.Count} | ";
            status += _history.CanUndo ? "UNDO ? | " : "UNDO ? | ";
            status += _history.CanRedo ? "REDO ?" : "REDO ?";
            lblStatus.Text = status;
        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {
            if (!_isRestoringState)
            {
                // Actualizar estado sin guardar
                UpdateStatus();
            }
        }
    }
}