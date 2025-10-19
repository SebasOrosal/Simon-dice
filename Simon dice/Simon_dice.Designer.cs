namespace Simon_dice
{
    partial class Simon_dice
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
            this.btn_iniciar = new System.Windows.Forms.Button();
            this.btn_azul = new System.Windows.Forms.Button();
            this.btn_amarillo = new System.Windows.Forms.Button();
            this.btn_rojo = new System.Windows.Forms.Button();
            this.btn_verde = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_iniciar
            // 
            this.btn_iniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btn_iniciar.Location = new System.Drawing.Point(95, 94);
            this.btn_iniciar.Name = "btn_iniciar";
            this.btn_iniciar.Size = new System.Drawing.Size(140, 140);
            this.btn_iniciar.TabIndex = 9;
            this.btn_iniciar.Text = "Iniciar";
            this.btn_iniciar.UseVisualStyleBackColor = false;
            this.btn_iniciar.Click += new System.EventHandler(this.btn_iniciar_Click);
            // 
            // btn_azul
            // 
            this.btn_azul.BackColor = System.Drawing.Color.Blue;
            this.btn_azul.Location = new System.Drawing.Point(170, 168);
            this.btn_azul.Name = "btn_azul";
            this.btn_azul.Size = new System.Drawing.Size(150, 150);
            this.btn_azul.TabIndex = 8;
            this.btn_azul.UseVisualStyleBackColor = false;
            this.btn_azul.Click += new System.EventHandler(this.btn_azul_Click);
            // 
            // btn_amarillo
            // 
            this.btn_amarillo.BackColor = System.Drawing.Color.Yellow;
            this.btn_amarillo.Location = new System.Drawing.Point(14, 168);
            this.btn_amarillo.Name = "btn_amarillo";
            this.btn_amarillo.Size = new System.Drawing.Size(150, 150);
            this.btn_amarillo.TabIndex = 7;
            this.btn_amarillo.UseVisualStyleBackColor = false;
            this.btn_amarillo.Click += new System.EventHandler(this.btn_amarillo_Click);
            // 
            // btn_rojo
            // 
            this.btn_rojo.BackColor = System.Drawing.Color.Red;
            this.btn_rojo.Location = new System.Drawing.Point(170, 12);
            this.btn_rojo.Name = "btn_rojo";
            this.btn_rojo.Size = new System.Drawing.Size(150, 150);
            this.btn_rojo.TabIndex = 6;
            this.btn_rojo.UseVisualStyleBackColor = false;
            this.btn_rojo.Click += new System.EventHandler(this.btn_rojo_Click);
            // 
            // btn_verde
            // 
            this.btn_verde.AccessibleRole = System.Windows.Forms.AccessibleRole.Window;
            this.btn_verde.BackColor = System.Drawing.Color.Lime;
            this.btn_verde.Location = new System.Drawing.Point(14, 12);
            this.btn_verde.Name = "btn_verde";
            this.btn_verde.Size = new System.Drawing.Size(150, 150);
            this.btn_verde.TabIndex = 5;
            this.btn_verde.UseVisualStyleBackColor = false;
            this.btn_verde.Click += new System.EventHandler(this.btn_verde_Click);
            // 
            // Simon_dice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 331);
            this.Controls.Add(this.btn_iniciar);
            this.Controls.Add(this.btn_azul);
            this.Controls.Add(this.btn_amarillo);
            this.Controls.Add(this.btn_rojo);
            this.Controls.Add(this.btn_verde);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Simon_dice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simon dice";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_iniciar;
        public System.Windows.Forms.Button btn_azul;
        public System.Windows.Forms.Button btn_amarillo;
        public System.Windows.Forms.Button btn_rojo;
        public System.Windows.Forms.Button btn_verde;
    }
}

