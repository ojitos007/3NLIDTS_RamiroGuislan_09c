namespace _3NLIDTS_RamiroGuislan_09c
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.Label labelEstado;
        private System.Windows.Forms.Label lblEstadoConexion;
        private System.Windows.Forms.Label labelLimite;
        private System.Windows.Forms.MaskedTextBox txtLimTemp;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnDesconectar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitulo = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.labelEstado = new System.Windows.Forms.Label();
            this.lblEstadoConexion = new System.Windows.Forms.Label();
            this.labelLimite = new System.Windows.Forms.Label();
            this.txtLimTemp = new System.Windows.Forms.MaskedTextBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelTitulo.Location = new System.Drawing.Point(296, 40);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(175, 21);
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "Temperatura actual (°C):";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblTemperatura.Location = new System.Drawing.Point(315, 82);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(125, 65);
            this.lblTemperatura.TabIndex = 1;
            this.lblTemperatura.Text = "00.0";
            // 
            // labelEstado
            // 
            this.labelEstado.AutoSize = true;
            this.labelEstado.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.labelEstado.Location = new System.Drawing.Point(16, 57);
            this.labelEstado.Name = "labelEstado";
            this.labelEstado.Size = new System.Drawing.Size(51, 17);
            this.labelEstado.TabIndex = 2;
            this.labelEstado.Text = "Estado:";
            // 
            // lblEstadoConexion
            // 
            this.lblEstadoConexion.AutoSize = true;
            this.lblEstadoConexion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEstadoConexion.ForeColor = System.Drawing.Color.Red;
            this.lblEstadoConexion.Location = new System.Drawing.Point(76, 57);
            this.lblEstadoConexion.Name = "lblEstadoConexion";
            this.lblEstadoConexion.Size = new System.Drawing.Size(94, 17);
            this.lblEstadoConexion.TabIndex = 3;
            this.lblEstadoConexion.Text = "Desconectado";
            // 
            // labelLimite
            // 
            this.labelLimite.AutoSize = true;
            this.labelLimite.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.labelLimite.Location = new System.Drawing.Point(16, 100);
            this.labelLimite.Name = "labelLimite";
            this.labelLimite.Size = new System.Drawing.Size(70, 17);
            this.labelLimite.TabIndex = 4;
            this.labelLimite.Text = "Límite (°C):";
            // 
            // txtLimTemp
            // 
            this.txtLimTemp.Location = new System.Drawing.Point(104, 98);
            this.txtLimTemp.Mask = "000";
            this.txtLimTemp.Name = "txtLimTemp";
            this.txtLimTemp.Size = new System.Drawing.Size(89, 23);
            this.txtLimTemp.TabIndex = 5;
            this.txtLimTemp.ValidatingType = typeof(int);
            this.txtLimTemp.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.maskedTextBox1_MaskInputRejected);
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(26, 228);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(148, 34);
            this.btnConectar.TabIndex = 6;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Enabled = false;
            this.btnDesconectar.Location = new System.Drawing.Point(190, 228);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(148, 34);
            this.btnDesconectar.TabIndex = 7;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 317);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.txtLimTemp);
            this.Controls.Add(this.labelLimite);
            this.Controls.Add(this.lblEstadoConexion);
            this.Controls.Add(this.labelEstado);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.labelTitulo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "_3NLIDTS_HazielGomez_08c - Monitor LM35";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
