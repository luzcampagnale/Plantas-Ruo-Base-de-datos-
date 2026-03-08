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
            this.components = new System.ComponentModel.Container();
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
            this.picturePlanta = new System.Windows.Forms.PictureBox();
            this.imagen = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Aceptarb1 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.cantnum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picturePlanta)).BeginInit();
            this.SuspendLayout();
            // 
            // nombre1
            // 
            this.nombre1.AutoSize = true;
            this.nombre1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nombre1.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nombre1.ForeColor = System.Drawing.Color.White;
            this.nombre1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.nombre1.Location = new System.Drawing.Point(37, 80);
            this.nombre1.Name = "nombre1";
            this.nombre1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.nombre1.Size = new System.Drawing.Size(79, 23);
            this.nombre1.TabIndex = 0;
            this.nombre1.Text = "Nombre";
            this.nombre1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // estacion2
            // 
            this.estacion2.AutoSize = true;
            this.estacion2.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.estacion2.ForeColor = System.Drawing.Color.White;
            this.estacion2.Location = new System.Drawing.Point(37, 120);
            this.estacion2.Name = "estacion2";
            this.estacion2.Size = new System.Drawing.Size(81, 23);
            this.estacion2.TabIndex = 1;
            this.estacion2.Text = "Estacion";
            // 
            // origen3
            // 
            this.origen3.AutoSize = true;
            this.origen3.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.origen3.ForeColor = System.Drawing.Color.White;
            this.origen3.Location = new System.Drawing.Point(37, 166);
            this.origen3.Name = "origen3";
            this.origen3.Size = new System.Drawing.Size(67, 23);
            this.origen3.TabIndex = 2;
            this.origen3.Text = "Origen";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Corbel", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.LightYellow;
            this.label4.Location = new System.Drawing.Point(270, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(289, 36);
            this.label4.TabIndex = 3;
            this.label4.Text = "Formulario Plantas🪴";
            // 
            // cajanombre1
            // 
            this.cajanombre1.Location = new System.Drawing.Point(146, 79);
            this.cajanombre1.Name = "cajanombre1";
            this.cajanombre1.Size = new System.Drawing.Size(120, 20);
            this.cajanombre1.TabIndex = 4;
            this.cajanombre1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ValidacionAgregarsoloLetras);
            // 
            // cajaestacion2
            // 
            this.cajaestacion2.Location = new System.Drawing.Point(146, 122);
            this.cajaestacion2.Name = "cajaestacion2";
            this.cajaestacion2.Size = new System.Drawing.Size(120, 20);
            this.cajaestacion2.TabIndex = 5;
            this.cajaestacion2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ValidacionAgregarsoloLetras);
            // 
            // cajaorigen3
            // 
            this.cajaorigen3.ForeColor = System.Drawing.Color.Gray;
            this.cajaorigen3.Location = new System.Drawing.Point(146, 168);
            this.cajaorigen3.Name = "cajaorigen3";
            this.cajaorigen3.Size = new System.Drawing.Size(120, 20);
            this.cajaorigen3.TabIndex = 6;
            this.cajaorigen3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ValidacionAgregarsoloLetras);
            // 
            // UrlImagen
            // 
            this.UrlImagen.AutoSize = true;
            this.UrlImagen.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UrlImagen.ForeColor = System.Drawing.Color.White;
            this.UrlImagen.Location = new System.Drawing.Point(37, 213);
            this.UrlImagen.Name = "UrlImagen";
            this.UrlImagen.Size = new System.Drawing.Size(100, 23);
            this.UrlImagen.TabIndex = 7;
            this.UrlImagen.Text = "Imagen Url";
            // 
            // imagenurl
            // 
            this.imagenurl.BackColor = System.Drawing.SystemColors.Window;
            this.imagenurl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imagenurl.ForeColor = System.Drawing.SystemColors.Window;
            this.imagenurl.Location = new System.Drawing.Point(146, 215);
            this.imagenurl.Name = "imagenurl";
            this.imagenurl.Size = new System.Drawing.Size(120, 20);
            this.imagenurl.TabIndex = 8;
            this.imagenurl.Leave += new System.EventHandler(this.imagenurl_Leave);
            // 
            // Descripcion2
            // 
            this.Descripcion2.AutoSize = true;
            this.Descripcion2.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Descripcion2.ForeColor = System.Drawing.Color.White;
            this.Descripcion2.Location = new System.Drawing.Point(37, 263);
            this.Descripcion2.Name = "Descripcion2";
            this.Descripcion2.Size = new System.Drawing.Size(53, 23);
            this.Descripcion2.TabIndex = 9;
            this.Descripcion2.Text = "Tipo:";
            // 
            // cantidad6
            // 
            this.cantidad6.AutoSize = true;
            this.cantidad6.Font = new System.Drawing.Font("Corbel", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cantidad6.ForeColor = System.Drawing.Color.White;
            this.cantidad6.Location = new System.Drawing.Point(37, 315);
            this.cantidad6.Name = "cantidad6";
            this.cantidad6.Size = new System.Drawing.Size(92, 23);
            this.cantidad6.TabIndex = 11;
            this.cantidad6.Text = "Cantidad:";
            // 
            // cantnum
            // 
            this.cantnum.Location = new System.Drawing.Point(146, 315);
            this.cantnum.Name = "cantnum";
            this.cantnum.Size = new System.Drawing.Size(120, 20);
            this.cantnum.TabIndex = 12;
            // 
            // combotipo
            // 
            this.combotipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combotipo.FormattingEnabled = true;
            this.combotipo.Location = new System.Drawing.Point(145, 267);
            this.combotipo.Name = "combotipo";
            this.combotipo.Size = new System.Drawing.Size(121, 21);
            this.combotipo.TabIndex = 13;
            this.combotipo.SelectedIndexChanged += new System.EventHandler(this.combotipo_SelectedIndexChanged);
            // 
            // picturePlanta
            // 
            this.picturePlanta.Location = new System.Drawing.Point(432, 80);
            this.picturePlanta.Name = "picturePlanta";
            this.picturePlanta.Size = new System.Drawing.Size(333, 217);
            this.picturePlanta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picturePlanta.TabIndex = 16;
            this.picturePlanta.TabStop = false;
            // 
            // imagen
            // 
            this.imagen.BackColor = System.Drawing.Color.YellowGreen;
            this.imagen.Location = new System.Drawing.Point(325, 215);
            this.imagen.Name = "imagen";
            this.imagen.Size = new System.Drawing.Size(52, 23);
            this.imagen.TabIndex = 17;
            this.imagen.Text = "+";
            this.imagen.UseVisualStyleBackColor = false;
            this.imagen.Click += new System.EventHandler(this.imagen_Click);
            // 
            // toolTip1
            // 
            this.toolTip1.Popup += new System.Windows.Forms.PopupEventHandler(this.toolTip1_Popup);
            // 
            // Aceptarb1
            // 
            this.Aceptarb1.Location = new System.Drawing.Point(252, 379);
            this.Aceptarb1.Name = "Aceptarb1";
            this.Aceptarb1.Size = new System.Drawing.Size(75, 23);
            this.Aceptarb1.TabIndex = 18;
            this.Aceptarb1.Text = "Aceptar";
            this.Aceptarb1.UseVisualStyleBackColor = true;
            this.Aceptarb1.Click += new System.EventHandler(this.Aceptarb1_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(390, 379);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 19;
            this.button1.Text = "Cancelar";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // FormularioPlantasRuo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Aceptarb1);
            this.Controls.Add(this.imagen);
            this.Controls.Add(this.picturePlanta);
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
            this.ForeColor = System.Drawing.Color.Black;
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
        private System.Windows.Forms.PictureBox picturePlanta;
        private System.Windows.Forms.Button imagen;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button Aceptarb1;
        private System.Windows.Forms.Button button1;
    }
}