namespace KBJK_Control.Telas.Administracao;
partial class FrmPerfis
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitulo;
    private DataGridView dgvUsuarios;
    private ComboBox cmbPerfil;
    private Button btnAplicar;
    private Button btnAuditoria;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        lblTitulo = new Label(); dgvUsuarios = new DataGridView(); cmbPerfil = new ComboBox(); btnAplicar = new Button(); btnAuditoria = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit(); SuspendLayout();
        lblTitulo.AutoSize = true; lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold); lblTitulo.Location = new Point(20, 16); lblTitulo.Name = "lblTitulo"; lblTitulo.Text = "Perfis de acesso";
        dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvUsuarios.Location = new Point(24, 58); dgvUsuarios.Size = new Size(652, 300); dgvUsuarios.Name = "dgvUsuarios"; dgvUsuarios.ReadOnly = true; dgvUsuarios.AllowUserToAddRows = false; dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvUsuarios.MultiSelect = false;
        cmbPerfil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; cmbPerfil.DropDownStyle = ComboBoxStyle.DropDownList; cmbPerfil.Items.AddRange(new object[] { "Recepcionista", "Administrador" }); cmbPerfil.Location = new Point(24, 380); cmbPerfil.Size = new Size(220, 25); cmbPerfil.Name = "cmbPerfil";
        btnAplicar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnAplicar.BackColor = Color.FromArgb(232, 185, 63); btnAplicar.FlatStyle = FlatStyle.Flat; btnAplicar.FlatAppearance.BorderSize = 0; btnAplicar.Location = new Point(526, 370); btnAplicar.Size = new Size(150, 40); btnAplicar.Name = "btnAplicar"; btnAplicar.Text = "Aplicar perfil"; btnAplicar.UseVisualStyleBackColor = false; btnAplicar.Click += btnAplicar_Click;
        btnAuditoria.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnAuditoria.Location = new Point(352, 370); btnAuditoria.Size = new Size(160, 40); btnAuditoria.Name = "btnAuditoria"; btnAuditoria.Text = "Histórico de ações"; btnAuditoria.Click += btnAuditoria_Click;
        AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(700, 430); MinimumSize = new Size(550, 340); StartPosition = FormStartPosition.CenterParent; Text = "KBJ Control - Perfis"; Controls.Add(lblTitulo); Controls.Add(dgvUsuarios); Controls.Add(cmbPerfil); Controls.Add(btnAplicar); Controls.Add(btnAuditoria); Load += FrmPerfis_Load;
        ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit(); ResumeLayout(false); PerformLayout();
    }
}
