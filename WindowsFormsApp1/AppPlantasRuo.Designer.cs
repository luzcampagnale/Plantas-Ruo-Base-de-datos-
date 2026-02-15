namespace WindowsFormsApp1
{
    partial class AppPlantasRuo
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
            this.PictureboxPlantas = new System.Windows.Forms.PictureBox();
            this.Datos = new System.Windows.Forms.DataGridView();
            this.RUO = new System.Windows.Forms.Label();
            this.agregarApp = new System.Windows.Forms.Label();
            this.Modificar2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PictureboxPlantas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Datos)).BeginInit();
            this.SuspendLayout();
            // 
            // PictureboxPlantas
            // 
            this.PictureboxPlantas.Location = new System.Drawing.Point(448, 113);
            this.PictureboxPlantas.Name = "PictureboxPlantas";
            this.PictureboxPlantas.Size = new System.Drawing.Size(246, 150);
            this.PictureboxPlantas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureboxPlantas.TabIndex = 0;
            this.PictureboxPlantas.TabStop = false;
            // 
            // Datos
            // 
            this.Datos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Datos.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.Datos.Location = new System.Drawing.Point(24, 113);
            this.Datos.MultiSelect = false;
            this.Datos.Name = "Datos";
            this.Datos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Datos.Size = new System.Drawing.Size(409, 150);
            this.Datos.TabIndex = 1;
            this.Datos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.Datos.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // RUO
            // 
            this.RUO.AutoSize = true;
            this.RUO.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RUO.Location = new System.Drawing.Point(274, 39);
            this.RUO.Name = "RUO";
            this.RUO.Size = new System.Drawing.Size(267, 42);
            this.RUO.TabIndex = 2;
            this.RUO.Text = "RUO PLANTAS";
            // 
            // agregarApp
            // 
            this.agregarApp.AutoSize = true;
            this.agregarApp.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.agregarApp.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.agregarApp.ForeColor = System.Drawing.SystemColors.ControlText;
            this.agregarApp.Location = new System.Drawing.Point(39, 285);
            this.agregarApp.Name = "agregarApp";
            this.agregarApp.Size = new System.Drawing.Size(59, 18);
            this.agregarApp.TabIndex = 3;
            this.agregarApp.Text = "Agregar";
            this.agregarApp.Click += new System.EventHandler(this.agregarApp_Click);
            // 
            // Modificar2
            // 
            this.Modificar2.AutoSize = true;
            this.Modificar2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Modificar2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Modificar2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Modificar2.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.Modificar2.Location = new System.Drawing.Point(118, 285);
            this.Modificar2.Name = "Modificar2";
            this.Modificar2.Size = new System.Drawing.Size(65, 18);
            this.Modificar2.TabIndex = 4;
            this.Modificar2.Text = "Modificar";
            this.Modificar2.Click += new System.EventHandler(this.Modificar2_Click);
            // 
            // AppPlantasRuo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Modificar2);
            this.Controls.Add(this.agregarApp);
            this.Controls.Add(this.RUO);
            this.Controls.Add(this.Datos);
            this.Controls.Add(this.PictureboxPlantas);
            this.Name = "AppPlantasRuo";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PictureboxPlantas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Datos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PictureboxPlantas;
        private System.Windows.Forms.DataGridView Datos;
        private System.Windows.Forms.Label RUO;
        private System.Windows.Forms.Label agregarApp;
        private System.Windows.Forms.Label Modificar2;
    }
}

