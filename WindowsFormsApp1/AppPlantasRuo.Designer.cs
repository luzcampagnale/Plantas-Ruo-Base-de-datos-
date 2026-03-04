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
            this.RUO = new System.Windows.Forms.Label();
            this.datos = new System.Windows.Forms.DataGridView();
            this.filtrotxt = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.Aceptartxt = new System.Windows.Forms.Button();
            this.Modificar = new System.Windows.Forms.Button();
            this.Eliminartxt = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PictureboxPlantas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // PictureboxPlantas
            // 
            this.PictureboxPlantas.Location = new System.Drawing.Point(508, 168);
            this.PictureboxPlantas.Name = "PictureboxPlantas";
            this.PictureboxPlantas.Size = new System.Drawing.Size(265, 165);
            this.PictureboxPlantas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureboxPlantas.TabIndex = 0;
            this.PictureboxPlantas.TabStop = false;
            // 
            // RUO
            // 
            this.RUO.AutoSize = true;
            this.RUO.BackColor = System.Drawing.Color.Ivory;
            this.RUO.Font = new System.Drawing.Font("Tahoma", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RUO.ForeColor = System.Drawing.Color.OliveDrab;
            this.RUO.Location = new System.Drawing.Point(166, 71);
            this.RUO.Name = "RUO";
            this.RUO.Size = new System.Drawing.Size(321, 42);
            this.RUO.TabIndex = 2;
            this.RUO.Text = "RUO PLANTAS 🪴";
            this.RUO.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // datos
            // 
            this.datos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datos.Location = new System.Drawing.Point(92, 168);
            this.datos.Name = "datos";
            this.datos.Size = new System.Drawing.Size(410, 165);
            this.datos.TabIndex = 5;
            this.datos.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // filtrotxt
            // 
            this.filtrotxt.AutoSize = true;
            this.filtrotxt.BackColor = System.Drawing.Color.White;
            this.filtrotxt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.filtrotxt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filtrotxt.ForeColor = System.Drawing.Color.ForestGreen;
            this.filtrotxt.Location = new System.Drawing.Point(79, 137);
            this.filtrotxt.Name = "filtrotxt";
            this.filtrotxt.Size = new System.Drawing.Size(49, 21);
            this.filtrotxt.TabIndex = 8;
            this.filtrotxt.Text = "Filtro:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(134, 137);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(354, 20);
            this.textBox1.TabIndex = 9;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button1
            // 
            this.button1.ForeColor = System.Drawing.Color.ForestGreen;
            this.button1.Location = new System.Drawing.Point(494, 134);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Buscar";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Aceptartxt
            // 
            this.Aceptartxt.Location = new System.Drawing.Point(113, 347);
            this.Aceptartxt.Name = "Aceptartxt";
            this.Aceptartxt.Size = new System.Drawing.Size(75, 28);
            this.Aceptartxt.TabIndex = 17;
            this.Aceptartxt.Text = "Agregar";
            this.Aceptartxt.UseVisualStyleBackColor = true;
            this.Aceptartxt.Click += new System.EventHandler(this.Aceptartxt_Click);
            // 
            // Modificar
            // 
            this.Modificar.Location = new System.Drawing.Point(210, 347);
            this.Modificar.Name = "Modificar";
            this.Modificar.Size = new System.Drawing.Size(75, 28);
            this.Modificar.TabIndex = 18;
            this.Modificar.Text = "Modificar";
            this.Modificar.UseVisualStyleBackColor = true;
            this.Modificar.Click += new System.EventHandler(this.button3_Click);
            // 
            // Eliminartxt
            // 
            this.Eliminartxt.Location = new System.Drawing.Point(309, 347);
            this.Eliminartxt.Name = "Eliminartxt";
            this.Eliminartxt.Size = new System.Drawing.Size(75, 28);
            this.Eliminartxt.TabIndex = 19;
            this.Eliminartxt.Text = "Eliminar";
            this.Eliminartxt.UseVisualStyleBackColor = true;
            this.Eliminartxt.Click += new System.EventHandler(this.Eliminartxt_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.images;
            this.pictureBox1.Location = new System.Drawing.Point(13, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(115, 71);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // AppPlantasRuo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1183, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Eliminartxt);
            this.Controls.Add(this.Modificar);
            this.Controls.Add(this.Aceptartxt);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.filtrotxt);
            this.Controls.Add(this.datos);
            this.Controls.Add(this.RUO);
            this.Controls.Add(this.PictureboxPlantas);
            this.ForeColor = System.Drawing.Color.ForestGreen;
            this.Name = "AppPlantasRuo";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PictureboxPlantas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PictureboxPlantas;
        private System.Windows.Forms.Label RUO;
        private System.Windows.Forms.DataGridView datos;
        private System.Windows.Forms.Label filtrotxt;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button Aceptartxt;
        private System.Windows.Forms.Button Modificar;
        private System.Windows.Forms.Button Eliminartxt;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

