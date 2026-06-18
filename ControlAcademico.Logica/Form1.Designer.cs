namespace ControlAcademico.Logica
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtMateria = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCalificacion = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCreditos = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lstMaterias = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMetaPromedio = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCreditosFaltantes = new System.Windows.Forms.TextBox();
            this.btnPredecir = new System.Windows.Forms.Button();
            this.lblPrediccion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre de la Materia";
            // 
            // txtMateria
            // 
            this.txtMateria.Location = new System.Drawing.Point(13, 30);
            this.txtMateria.Name = "txtMateria";
            this.txtMateria.Size = new System.Drawing.Size(100, 20);
            this.txtMateria.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Calificacion";
            // 
            // txtCalificacion
            // 
            this.txtCalificacion.Location = new System.Drawing.Point(12, 85);
            this.txtCalificacion.Name = "txtCalificacion";
            this.txtCalificacion.Size = new System.Drawing.Size(100, 20);
            this.txtCalificacion.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Creditos";
            // 
            // txtCreditos
            // 
            this.txtCreditos.Location = new System.Drawing.Point(16, 144);
            this.txtCreditos.Name = "txtCreditos";
            this.txtCreditos.Size = new System.Drawing.Size(100, 20);
            this.txtCreditos.TabIndex = 5;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(12, 171);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(109, 23);
            this.btnAgregar.TabIndex = 6;
            this.btnAgregar.Text = "Agregar materia";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lstMaterias
            // 
            this.lstMaterias.FormattingEnabled = true;
            this.lstMaterias.Location = new System.Drawing.Point(153, 13);
            this.lstMaterias.Name = "lstMaterias";
            this.lstMaterias.Size = new System.Drawing.Size(120, 95);
            this.lstMaterias.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(150, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Promedio actual";
            // 
            // lblPromedio
            // 
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Location = new System.Drawing.Point(150, 151);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(28, 13);
            this.lblPromedio.TabIndex = 9;
            this.lblPromedio.Text = "0.00";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(300, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Meta de promedio deseado";
            // 
            // txtMetaPromedio
            // 
            this.txtMetaPromedio.Location = new System.Drawing.Point(303, 30);
            this.txtMetaPromedio.Name = "txtMetaPromedio";
            this.txtMetaPromedio.Size = new System.Drawing.Size(100, 20);
            this.txtMetaPromedio.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(300, 69);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Creditos faltantes para cursar";
            // 
            // txtCreditosFaltantes
            // 
            this.txtCreditosFaltantes.Location = new System.Drawing.Point(303, 88);
            this.txtCreditosFaltantes.Name = "txtCreditosFaltantes";
            this.txtCreditosFaltantes.Size = new System.Drawing.Size(100, 20);
            this.txtCreditosFaltantes.TabIndex = 13;
            // 
            // btnPredecir
            // 
            this.btnPredecir.Location = new System.Drawing.Point(303, 128);
            this.btnPredecir.Name = "btnPredecir";
            this.btnPredecir.Size = new System.Drawing.Size(133, 23);
            this.btnPredecir.TabIndex = 14;
            this.btnPredecir.Text = "Calcular nota necesaria";
            this.btnPredecir.UseVisualStyleBackColor = true;
            this.btnPredecir.Click += new System.EventHandler(this.btnPredecir_Click);
            // 
            // lblPrediccion
            // 
            this.lblPrediccion.AutoSize = true;
            this.lblPrediccion.Location = new System.Drawing.Point(300, 154);
            this.lblPrediccion.Name = "lblPrediccion";
            this.lblPrediccion.Size = new System.Drawing.Size(28, 13);
            this.lblPrediccion.TabIndex = 15;
            this.lblPrediccion.Text = "0.00";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(508, 266);
            this.Controls.Add(this.lblPrediccion);
            this.Controls.Add(this.btnPredecir);
            this.Controls.Add(this.txtCreditosFaltantes);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtMetaPromedio);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblPromedio);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lstMaterias);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.txtCreditos);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCalificacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMateria);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMateria;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCalificacion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCreditos;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ListBox lstMaterias;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMetaPromedio;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCreditosFaltantes;
        private System.Windows.Forms.Button btnPredecir;
        private System.Windows.Forms.Label lblPrediccion;
    }
}

