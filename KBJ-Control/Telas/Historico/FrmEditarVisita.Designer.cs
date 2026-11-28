namespace KBJK_Control.Telas.Historico;
partial class FrmEditarVisita
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitulo, lblEmpresa, lblDestino, lblObservacoes;
    private TextBox txtEmpresa, txtDestino, txtObservacoes;
    private Button btnSalvar, btnCancelar;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        lblTitulo=new Label(); lblEmpresa=new Label(); lblDestino=new Label(); lblObservacoes=new Label(); txtEmpresa=new TextBox(); txtDestino=new TextBox(); txtObservacoes=new TextBox(); btnSalvar=new Button(); btnCancelar=new Button(); SuspendLayout();
        lblTitulo.AutoSize=true; lblTitulo.Font=new Font("Segoe UI",16F,FontStyle.Bold); lblTitulo.Location=new Point(24,16); lblTitulo.Name="lblTitulo"; lblTitulo.Text="Editar informações da visita";
        lblEmpresa.AutoSize=true; lblEmpresa.Location=new Point(24,65); lblEmpresa.Name="lblEmpresa"; lblEmpresa.Text="Empresa de origem";
        txtEmpresa.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right; txtEmpresa.Location=new Point(24,86); txtEmpresa.Size=new Size(552,25); txtEmpresa.Name="txtEmpresa"; txtEmpresa.MaxLength=150;
        lblDestino.AutoSize=true; lblDestino.Location=new Point(24,125); lblDestino.Name="lblDestino"; lblDestino.Text="Pessoa ou setor visitado *";
        txtDestino.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right; txtDestino.Location=new Point(24,146); txtDestino.Size=new Size(552,25); txtDestino.Name="txtDestino"; txtDestino.MaxLength=150;
        lblObservacoes.AutoSize=true; lblObservacoes.Location=new Point(24,185); lblObservacoes.Name="lblObservacoes"; lblObservacoes.Text="Observações";
        txtObservacoes.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right; txtObservacoes.Location=new Point(24,206); txtObservacoes.Size=new Size(552,80); txtObservacoes.Multiline=true; txtObservacoes.Name="txtObservacoes"; txtObservacoes.MaxLength=255;
        btnSalvar.Anchor=AnchorStyles.Bottom|AnchorStyles.Right; btnSalvar.BackColor=Color.FromArgb(232,185,63); btnSalvar.FlatStyle=FlatStyle.Flat; btnSalvar.FlatAppearance.BorderSize=0; btnSalvar.Location=new Point(426,306); btnSalvar.Size=new Size(150,40); btnSalvar.Name="btnSalvar"; btnSalvar.Text="Salvar alterações"; btnSalvar.UseVisualStyleBackColor=false; btnSalvar.Click+=btnSalvar_Click;
        btnCancelar.Anchor=AnchorStyles.Bottom|AnchorStyles.Right; btnCancelar.Location=new Point(294,306); btnCancelar.Size=new Size(120,40); btnCancelar.Name="btnCancelar"; btnCancelar.Text="Cancelar"; btnCancelar.DialogResult=DialogResult.Cancel;
        ClientSize=new Size(600,365); MinimumSize=new Size(480,330); StartPosition=FormStartPosition.CenterParent; Text="KBJ Control - Editar visita"; Controls.AddRange(new Control[]{lblTitulo,lblEmpresa,txtEmpresa,lblDestino,txtDestino,lblObservacoes,txtObservacoes,btnSalvar,btnCancelar}); AcceptButton=btnSalvar; CancelButton=btnCancelar; ResumeLayout(false); PerformLayout();
    }
}
