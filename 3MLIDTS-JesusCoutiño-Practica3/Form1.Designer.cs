namespace _3MLIDTS_JesusCoutiño_Practica3
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblCel = new System.Windows.Forms.Label();
            this.lblFah = new System.Windows.Forms.Label();
            this.lblKelv = new System.Windows.Forms.Label();
            this.lblTempera = new System.Windows.Forms.Label();
            this.txtCel = new System.Windows.Forms.TextBox();
            this.txtFah = new System.Windows.Forms.TextBox();
            this.txtKelv = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.Khaki;
            this.btnAceptar.FlatAppearance.BorderSize = 0;
            this.btnAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.Location = new System.Drawing.Point(174, 366);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(149, 48);
            this.btnAceptar.TabIndex = 0;
            this.btnAceptar.Text = "Calcular";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.IndianRed;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(563, 366);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(149, 48);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblCel
            // 
            this.lblCel.AutoSize = true;
            this.lblCel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCel.Location = new System.Drawing.Point(255, 87);
            this.lblCel.Name = "lblCel";
            this.lblCel.Size = new System.Drawing.Size(84, 26);
            this.lblCel.TabIndex = 2;
            this.lblCel.Text = "Celsius";
            // 
            // lblFah
            // 
            this.lblFah.AutoSize = true;
            this.lblFah.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFah.Location = new System.Drawing.Point(255, 144);
            this.lblFah.Name = "lblFah";
            this.lblFah.Size = new System.Drawing.Size(115, 26);
            this.lblFah.TabIndex = 3;
            this.lblFah.Text = "Fahrenheit";
            // 
            // lblKelv
            // 
            this.lblKelv.AutoSize = true;
            this.lblKelv.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKelv.Location = new System.Drawing.Point(255, 201);
            this.lblKelv.Name = "lblKelv";
            this.lblKelv.Size = new System.Drawing.Size(72, 26);
            this.lblKelv.TabIndex = 4;
            this.lblKelv.Text = "Kelvin";
            // 
            // lblTempera
            // 
            this.lblTempera.AutoSize = true;
            this.lblTempera.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempera.Location = new System.Drawing.Point(314, 23);
            this.lblTempera.Name = "lblTempera";
            this.lblTempera.Size = new System.Drawing.Size(288, 26);
            this.lblTempera.TabIndex = 5;
            this.lblTempera.Text = "Convertidor de temperaturas";
            // 
            // txtCel
            // 
            this.txtCel.Location = new System.Drawing.Point(528, 91);
            this.txtCel.Name = "txtCel";
            this.txtCel.Size = new System.Drawing.Size(202, 22);
            this.txtCel.TabIndex = 6;
            // 
            // txtFah
            // 
            this.txtFah.Location = new System.Drawing.Point(528, 144);
            this.txtFah.Name = "txtFah";
            this.txtFah.Size = new System.Drawing.Size(202, 22);
            this.txtFah.TabIndex = 7;
            // 
            // txtKelv
            // 
            this.txtKelv.Location = new System.Drawing.Point(528, 201);
            this.txtKelv.Name = "txtKelv";
            this.txtKelv.Size = new System.Drawing.Size(202, 22);
            this.txtKelv.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(923, 515);
            this.Controls.Add(this.txtKelv);
            this.Controls.Add(this.txtFah);
            this.Controls.Add(this.txtCel);
            this.Controls.Add(this.lblTempera);
            this.Controls.Add(this.lblKelv);
            this.Controls.Add(this.lblFah);
            this.Controls.Add(this.lblCel);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnAceptar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblCel;
        private System.Windows.Forms.Label lblFah;
        private System.Windows.Forms.Label lblKelv;
        private System.Windows.Forms.Label lblTempera;
        private System.Windows.Forms.TextBox txtCel;
        private System.Windows.Forms.TextBox txtFah;
        private System.Windows.Forms.TextBox txtKelv;
    }
}

