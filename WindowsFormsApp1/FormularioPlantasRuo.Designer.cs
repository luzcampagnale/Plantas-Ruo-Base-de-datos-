namespace WindowsFormsApp1
{
    partial class FormularioPlantasRuo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.nombre1 = new System.Windows.Forms.Label();
            this.estacion2 = new System.Windows.Forms.Label();
            this.origen3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cajanombre1 = new System.Windows.Forms.TextBox();
            this.cajaestacion2 = new System.Windows.Forms.TextBox();
            this.cajaorigen3 = new System.Windows.Forms.TextBox();
            this.UrlImagen = new System.Windows.Forms.Label();
            this.imagenurl = new System.Windows.Forms.TextBox();
            this.Descripcion2 = new System.Windows.Forms.Label();
            this.cantidad6 = new System.Windows.Forms.Label();
            this.cantnum = new System.Windows.Forms.NumericUpDown();
            this.combotipo = new System.Windows.Forms.ComboBox();
            this.Aceptarboton = new System.Windows.Forms.Label();
            this.cancelarboton = new System.Windows.Forms.Label();
            this.picturePlanta = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.cantnum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePlanta)).BeginInit();
            this.SuspendLayout();
            // 
            // nombre1
            // 
            this.nombre1.AutoSize = true;
            this.nombre1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombre1.Location = new System.Drawing.Point(49, 80);
            this.nombre1.Name = "nombre1";
            this.nombre1.Size = new System.Drawing.Size(66, 19);
            this.nombre1.TabIndex = 0;
            this.nombre1.Text = "Nombre";
            // 
            // estacion2
            // 
            this.estacion2.AutoSize = true;
            this.estacion2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.estacion2.Location = new System.Drawing.Point(49, 120);
            this.estacion2.Name = "estacion2";
            this.estacion2.Size = new System.Drawing.Size(67, 19);
            this.estacion2.TabIndex = 1;
            this.estacion2.Text = "Estacion";
            // 
            // origen3
            // 
            this.origen3.AutoSize = true;
            this.origen3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.origen3.Location = new System.Drawing.Point(49, 166);
            this.origen3.Name = "origen3";
            this.origen3.Size = new System.Drawing.Size(57, 19);
            this.origen3.TabIndex = 2;
            this.origen3.Text = "Origen";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(312, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "RuoPlantas";
            // 
            // cajanombre1
            // 
            this.cajanombre1.Location = new System.Drawing.Point(158, 79);
            this.cajanombre1.Name = "cajanombre1";
            this.cajanombre1.Size = new System.Drawing.Size(120, 20);
            this.cajanombre1.TabIndex = 4;
            this.cajanombre1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cajaestacion2
            // 
            this.cajaestacion2.Location = new System.Drawing.Point(158, 122);
            this.cajaestacion2.Name = "cajaestacion2";
            this.cajaestacion2.Size = new System.Drawing.Size(120, 20);
            this.cajaestacion2.TabIndex = 5;
            // 
            // cajaorigen3
            // 
            this.cajaorigen3.Location = new System.Drawing.Point(158, 168);
            this.cajaorigen3.Name = "cajaorigen3";
            this.cajaorigen3.Size = new System.Drawing.Size(120, 20);
            this.cajaorigen3.TabIndex = 6;
            // 
            // UrlImagen
            // 
            this.UrlImagen.AutoSize = true;
            this.UrlImagen.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UrlImagen.Location = new System.Drawing.Point(49, 213);
            this.UrlImagen.Name = "UrlImagen";
            this.UrlImagen.Size = new System.Drawing.Size(89, 19);
            this.UrlImagen.TabIndex = 7;
            this.UrlImagen.Text = "Imagen Url";
            // 
            // imagenurl
            // 
            this.imagenurl.Location = new System.Drawing.Point(158, 215);
            this.imagenurl.Name = "imagenurl";
            this.imagenurl.Size = new System.Drawing.Size(120, 20);
            this.imagenurl.TabIndex = 8;
            this.imagenurl.Leave += new System.EventHandler(this.imagenurl_Leave);
            // 
            // Descripcion2
            // 
            this.Descripcion2.AutoSize = true;
            this.Descripcion2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Descripcion2.Location = new System.Drawing.Point(42, 269);
            this.Descripcion2.Name = "Descripcion2";
            this.Descripcion2.Size = new System.Drawing.Size(47, 19);
            this.Descripcion2.TabIndex = 9;
            this.Descripcion2.Text = "Tipo:";
            this.Descripcion2.Click += new System.EventHandler(this.Descripcion2_Click);
            // 
            // cantidad6
            // 
            this.cantidad6.AutoSize = true;
            this.cantidad6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cantidad6.Location = new System.Drawing.Point(49, 315);
            this.cantidad6.Name = "cantidad6";
            this.cantidad6.Size = new System.Drawing.Size(77, 19);
            this.cantidad6.TabIndex = 11;
            this.cantidad6.Text = "Cantidad:";
            // 
            // cantnum
            // 
            this.cantnum.Location = new System.Drawing.Point(158, 315);
            this.cantnum.Name = "cantnum";
            this.cantnum.Size = new System.Drawing.Size(120, 20);
            this.cantnum.TabIndex = 12;
            // 
            // combotipo
            // 
            this.combotipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combotipo.FormattingEnabled = true;
            this.combotipo.Location = new System.Drawing.Point(157, 267);
            this.combotipo.Name = "combotipo";
            this.combotipo.Size = new System.Drawing.Size(121, 21);
            this.combotipo.TabIndex = 13;
            this.combotipo.SelectedIndexChanged += new System.EventHandler(this.comboBoxplantas_SelectedIndexChanged);
            // 
            // Aceptarboton
            // 
            this.Aceptarboton.AutoSize = true;
            this.Aceptarboton.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Aceptarboton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Aceptarboton.Location = new System.Drawing.Point(251, 382);
            this.Aceptarboton.Name = "Aceptarboton";
            this.Aceptarboton.Size = new System.Drawing.Size(71, 16);
            this.Aceptarboton.TabIndex = 14;
            this.Aceptarboton.Text = "ACEPTAR";
            this.Aceptarboton.Click += new System.EventHandler(this.Aceptarboton_Click);
            // 
            // cancelarboton
            // 
            this.cancelarboton.AutoSize = true;
            this.cancelarboton.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cancelarboton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelarboton.Location = new System.Drawing.Point(377, 382);
            this.cancelarboton.Name = "cancelarboton";
            this.cancelarboton.Size = new System.Drawing.Size(79, 16);
            this.cancelarboton.TabIndex = 15;
            this.cancelarboton.Text = "CANCELAR";
            this.cancelarboton.Click += new System.EventHandler(this.cancelarboton_Click);
            // 
            // picturePlanta
            // 
            this.picturePlanta.Location = new System.Drawing.Point(367, 89);
            this.picturePlanta.Name = "picturePlanta";
            this.picturePlanta.Size = new System.Drawing.Size(333, 217);
            this.picturePlanta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picturePlanta.TabIndex = 16;
            this.picturePlanta.TabStop = false;
            this.picturePlanta.Click += new System.EventHandler(this.picturePlanta_Click);
            // 
            // FormularioPlantasRuo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.picturePlanta);
            this.Controls.Add(this.cancelarboton);
            this.Controls.Add(this.Aceptarboton);
            this.Controls.Add(this.combotipo);
            this.Controls.Add(this.cantnum);
            this.Controls.Add(this.cantidad6);
            this.Controls.Add(this.Descripcion2);
            this.Controls.Add(this.imagenurl);
            this.Controls.Add(this.UrlImagen);
            this.Controls.Add(this.cajaorigen3);
            this.Controls.Add(this.cajaestacion2);
            this.Controls.Add(this.cajanombre1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.origen3);
            this.Controls.Add(this.estacion2);
            this.Controls.Add(this.nombre1);
            this.Name = "FormularioPlantasRuo";
            this.Text = "FormularioPlantasRuo";
            this.Load += new System.EventHandler(this.FormularioPlantasRuo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cantnum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePlanta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nombre1;
        private System.Windows.Forms.Label estacion2;
        private System.Windows.Forms.Label origen3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox cajanombre1;
        private System.Windows.Forms.TextBox cajaestacion2;
        private System.Windows.Forms.TextBox cajaorigen3;
        private System.Windows.Forms.Label UrlImagen;
        private System.Windows.Forms.TextBox imagenurl;
        private System.Windows.Forms.Label Descripcion2;
        private System.Windows.Forms.Label cantidad6;
        private System.Windows.Forms.NumericUpDown cantnum;
        private System.Windows.Forms.ComboBox combotipo;
        private System.Windows.Forms.Label Aceptarboton;
        private System.Windows.Forms.Label cancelarboton;
        private System.Windows.Forms.PictureBox picturePlanta;
    }
}