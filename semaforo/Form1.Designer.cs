namespace semaforo
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnVermelho = new System.Windows.Forms.Button();
            this.btnVerde = new System.Windows.Forms.Button();
            this.btnAmarelo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnVermelhoRua2 = new System.Windows.Forms.Button();
            this.btnAmareloRua2 = new System.Windows.Forms.Button();
            this.btnVerdeRua2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.farolRua1 = new System.Windows.Forms.PictureBox();
            this.farolRua2 = new System.Windows.Forms.PictureBox();
            this.txtEstadoAtual = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.farolRua1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.farolRua2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnVermelho
            // 
            this.btnVermelho.Location = new System.Drawing.Point(171, 126);
            this.btnVermelho.Name = "btnVermelho";
            this.btnVermelho.Size = new System.Drawing.Size(75, 23);
            this.btnVermelho.TabIndex = 0;
            this.btnVermelho.Text = "Vermelho";
            this.btnVermelho.UseVisualStyleBackColor = true;
            this.btnVermelho.Click += new System.EventHandler(this.btnVermelho_Click);
            // 
            // btnVerde
            // 
            this.btnVerde.Location = new System.Drawing.Point(171, 184);
            this.btnVerde.Name = "btnVerde";
            this.btnVerde.Size = new System.Drawing.Size(75, 23);
            this.btnVerde.TabIndex = 1;
            this.btnVerde.Text = "Verde";
            this.btnVerde.UseVisualStyleBackColor = true;
            this.btnVerde.Click += new System.EventHandler(this.btnVerde_Click);
            // 
            // btnAmarelo
            // 
            this.btnAmarelo.Location = new System.Drawing.Point(171, 155);
            this.btnAmarelo.Name = "btnAmarelo";
            this.btnAmarelo.Size = new System.Drawing.Size(75, 23);
            this.btnAmarelo.TabIndex = 2;
            this.btnAmarelo.Text = "Amarelo";
            this.btnAmarelo.UseVisualStyleBackColor = true;
            this.btnAmarelo.Click += new System.EventHandler(this.btnAmarelo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Farol rua 1";
            // 
            // btnVermelhoRua2
            // 
            this.btnVermelhoRua2.Location = new System.Drawing.Point(495, 126);
            this.btnVermelhoRua2.Name = "btnVermelhoRua2";
            this.btnVermelhoRua2.Size = new System.Drawing.Size(75, 23);
            this.btnVermelhoRua2.TabIndex = 4;
            this.btnVermelhoRua2.Text = "Vermelho";
            this.btnVermelhoRua2.UseVisualStyleBackColor = true;
            this.btnVermelhoRua2.Click += new System.EventHandler(this.btnVermelhoRua2_Click);
            // 
            // btnAmareloRua2
            // 
            this.btnAmareloRua2.Location = new System.Drawing.Point(495, 155);
            this.btnAmareloRua2.Name = "btnAmareloRua2";
            this.btnAmareloRua2.Size = new System.Drawing.Size(75, 23);
            this.btnAmareloRua2.TabIndex = 5;
            this.btnAmareloRua2.Text = "Amarelo";
            this.btnAmareloRua2.UseVisualStyleBackColor = true;
            this.btnAmareloRua2.Click += new System.EventHandler(this.btnAmareloRua2_Click);
            // 
            // btnVerdeRua2
            // 
            this.btnVerdeRua2.Location = new System.Drawing.Point(495, 183);
            this.btnVerdeRua2.Name = "btnVerdeRua2";
            this.btnVerdeRua2.Size = new System.Drawing.Size(75, 23);
            this.btnVerdeRua2.TabIndex = 6;
            this.btnVerdeRua2.Text = "Verde";
            this.btnVerdeRua2.UseVisualStyleBackColor = true;
            this.btnVerdeRua2.Click += new System.EventHandler(this.btnVerdeRua2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(583, 65);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Farol rua 2";
            // 
            // farolRua1
            // 
            this.farolRua1.Location = new System.Drawing.Point(44, 126);
            this.farolRua1.Name = "farolRua1";
            this.farolRua1.Size = new System.Drawing.Size(80, 96);
            this.farolRua1.TabIndex = 8;
            this.farolRua1.TabStop = false;
            // 
            // farolRua2
            // 
            this.farolRua2.Location = new System.Drawing.Point(576, 126);
            this.farolRua2.Name = "farolRua2";
            this.farolRua2.Size = new System.Drawing.Size(80, 96);
            this.farolRua2.TabIndex = 9;
            this.farolRua2.TabStop = false;
            // 
            // txtEstadoAtual
            // 
            this.txtEstadoAtual.Location = new System.Drawing.Point(309, 58);
            this.txtEstadoAtual.Name = "txtEstadoAtual";
            this.txtEstadoAtual.Size = new System.Drawing.Size(100, 20);
            this.txtEstadoAtual.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtEstadoAtual);
            this.Controls.Add(this.farolRua2);
            this.Controls.Add(this.farolRua1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnVerdeRua2);
            this.Controls.Add(this.btnAmareloRua2);
            this.Controls.Add(this.btnVermelhoRua2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAmarelo);
            this.Controls.Add(this.btnVerde);
            this.Controls.Add(this.btnVermelho);
            this.Name = "Form1";
            this.Text = "Semaforo";
            ((System.ComponentModel.ISupportInitialize)(this.farolRua1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.farolRua2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnVermelho;
        private System.Windows.Forms.Button btnVerde;
        private System.Windows.Forms.Button btnAmarelo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnVermelhoRua2;
        private System.Windows.Forms.Button btnAmareloRua2;
        private System.Windows.Forms.Button btnVerdeRua2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox farolRua1;
        private System.Windows.Forms.PictureBox farolRua2;
        private System.Windows.Forms.TextBox txtEstadoAtual;
    }
}

