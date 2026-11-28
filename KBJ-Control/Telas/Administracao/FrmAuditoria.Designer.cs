namespace KBJK_Control.Telas.Administracao;
partial class FrmAuditoria
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitulo;
    private DataGridView dgvAuditoria;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        lblTitulo = new Label(); dgvAuditoria = new DataGridView(); ((System.ComponentModel.ISupportInitialize)dgvAuditoria).BeginInit(); SuspendLayout();
        lblTitulo.AutoSize = true; lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblTitulo.Location = new Point(20, 16); lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Histórico de ações";
        dgvAuditoria.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvAuditoria.Location = new Point(24, 58); dgvAuditoria.Size = new Size(752, 400); dgvAuditoria.Name = "dgvAuditoria"; dgvAuditoria.ReadOnly = true; dgvAuditoria.AllowUserToAddRows = false; dgvAuditoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvAuditoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        ClientSize = new Size(800, 480); MinimumSize = new Size(550, 300); StartPosition = FormStartPosition.CenterParent; Text = "KBJ Control - Auditoria"; Controls.Add(lblTitulo); Controls.Add(dgvAuditoria); Load += FrmAuditoria_Load; ((System.ComponentModel.ISupportInitialize)dgvAuditoria).EndInit(); ResumeLayout(false); PerformLayout();
    }
}
