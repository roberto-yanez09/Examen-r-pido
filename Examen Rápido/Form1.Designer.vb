<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Labelminutos = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.botonreset = New System.Windows.Forms.Button()
        Me.botonstartstop = New System.Windows.Forms.Button()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label = New System.Windows.Forms.Label()
        Me.Labelmilisegundos = New System.Windows.Forms.Label()
        Me.Labelsegundos = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Labelsegundotiempo = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Botonstop = New System.Windows.Forms.Button()
        Me.btonreset = New System.Windows.Forms.Button()
        Me.Labelminutotiempo = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Boton1min = New System.Windows.Forms.Button()
        Me.Boton5min = New System.Windows.Forms.Button()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft YaHei UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(387, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(235, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Cronómetro"
        '
        'Labelminutos
        '
        Me.Labelminutos.AutoSize = True
        Me.Labelminutos.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelminutos.Location = New System.Drawing.Point(356, 86)
        Me.Labelminutos.Name = "Labelminutos"
        Me.Labelminutos.Size = New System.Drawing.Size(104, 73)
        Me.Labelminutos.TabIndex = 3
        Me.Labelminutos.Text = "00"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1
        '
        'botonreset
        '
        Me.botonreset.Location = New System.Drawing.Point(484, 203)
        Me.botonreset.Name = "botonreset"
        Me.botonreset.Size = New System.Drawing.Size(71, 21)
        Me.botonreset.TabIndex = 5
        Me.botonreset.Text = "Reset"
        Me.botonreset.UseVisualStyleBackColor = True
        '
        'botonstartstop
        '
        Me.botonstartstop.Location = New System.Drawing.Point(369, 203)
        Me.botonstartstop.Name = "botonstartstop"
        Me.botonstartstop.Size = New System.Drawing.Size(71, 21)
        Me.botonstartstop.TabIndex = 6
        Me.botonstartstop.Text = "Start/stop"
        Me.botonstartstop.UseVisualStyleBackColor = True
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(366, 159)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(61, 16)
        Me.Label22.TabIndex = 7
        Me.Label22.Text = "minutos"
        '
        'Label
        '
        Me.Label.AutoSize = True
        Me.Label.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label.Location = New System.Drawing.Point(479, 159)
        Me.Label.Name = "Label"
        Me.Label.Size = New System.Drawing.Size(76, 16)
        Me.Label.TabIndex = 8
        Me.Label.Text = "segundos"
        '
        'Labelmilisegundos
        '
        Me.Labelmilisegundos.AutoSize = True
        Me.Labelmilisegundos.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelmilisegundos.Location = New System.Drawing.Point(579, 86)
        Me.Labelmilisegundos.Name = "Labelmilisegundos"
        Me.Labelmilisegundos.Size = New System.Drawing.Size(68, 73)
        Me.Labelmilisegundos.TabIndex = 9
        Me.Labelmilisegundos.Text = "0"
        '
        'Labelsegundos
        '
        Me.Labelsegundos.AutoSize = True
        Me.Labelsegundos.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelsegundos.Location = New System.Drawing.Point(469, 85)
        Me.Labelsegundos.Name = "Labelsegundos"
        Me.Labelsegundos.Size = New System.Drawing.Size(104, 73)
        Me.Labelsegundos.TabIndex = 10
        Me.Labelsegundos.Text = "00"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(453, 108)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(27, 37)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = ":"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(567, 127)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(23, 31)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(584, 378)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(0, 31)
        Me.Label2.TabIndex = 22
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(474, 356)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(27, 37)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = ":"
        '
        'Labelsegundotiempo
        '
        Me.Labelsegundotiempo.AutoSize = True
        Me.Labelsegundotiempo.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelsegundotiempo.Location = New System.Drawing.Point(486, 336)
        Me.Labelsegundotiempo.Name = "Labelsegundotiempo"
        Me.Labelsegundotiempo.Size = New System.Drawing.Size(104, 73)
        Me.Labelsegundotiempo.TabIndex = 20
        Me.Labelsegundotiempo.Text = "00"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(596, 337)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(0, 73)
        Me.Label7.TabIndex = 19
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(496, 410)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(76, 16)
        Me.Label8.TabIndex = 18
        Me.Label8.Text = "segundos"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(409, 410)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(61, 16)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "minutos"
        '
        'Botonstop
        '
        Me.Botonstop.Location = New System.Drawing.Point(430, 451)
        Me.Botonstop.Name = "Botonstop"
        Me.Botonstop.Size = New System.Drawing.Size(71, 21)
        Me.Botonstop.TabIndex = 16
        Me.Botonstop.Text = "Start/stop"
        Me.Botonstop.UseVisualStyleBackColor = True
        '
        'btonreset
        '
        Me.btonreset.Location = New System.Drawing.Point(536, 451)
        Me.btonreset.Name = "btonreset"
        Me.btonreset.Size = New System.Drawing.Size(71, 21)
        Me.btonreset.TabIndex = 15
        Me.btonreset.Text = "Reset"
        Me.btonreset.UseVisualStyleBackColor = True
        '
        'Labelminutotiempo
        '
        Me.Labelminutotiempo.AutoSize = True
        Me.Labelminutotiempo.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelminutotiempo.Location = New System.Drawing.Point(386, 337)
        Me.Labelminutotiempo.Name = "Labelminutotiempo"
        Me.Labelminutotiempo.Size = New System.Drawing.Size(104, 73)
        Me.Labelminutotiempo.TabIndex = 14
        Me.Labelminutotiempo.Text = "00"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft YaHei UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(361, 271)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(266, 46)
        Me.Label11.TabIndex = 13
        Me.Label11.Text = "Temporizador"
        '
        'Boton1min
        '
        Me.Boton1min.Location = New System.Drawing.Point(630, 389)
        Me.Boton1min.Name = "Boton1min"
        Me.Boton1min.Size = New System.Drawing.Size(71, 21)
        Me.Boton1min.TabIndex = 23
        Me.Boton1min.Text = "1 min"
        Me.Boton1min.UseVisualStyleBackColor = True
        '
        'Boton5min
        '
        Me.Boton5min.Location = New System.Drawing.Point(630, 356)
        Me.Boton5min.Name = "Boton5min"
        Me.Boton5min.Size = New System.Drawing.Size(71, 21)
        Me.Boton5min.TabIndex = 24
        Me.Boton5min.Text = "5 min"
        Me.Boton5min.UseVisualStyleBackColor = True
        '
        'Timer2
        '
        Me.Timer2.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 554)
        Me.Controls.Add(Me.Boton5min)
        Me.Controls.Add(Me.Boton1min)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Labelsegundotiempo)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Botonstop)
        Me.Controls.Add(Me.btonreset)
        Me.Controls.Add(Me.Labelminutotiempo)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Labelsegundos)
        Me.Controls.Add(Me.Labelmilisegundos)
        Me.Controls.Add(Me.Label)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.botonstartstop)
        Me.Controls.Add(Me.botonreset)
        Me.Controls.Add(Me.Labelminutos)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Labelminutos As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents botonreset As Button
    Friend WithEvents botonstartstop As Button
    Friend WithEvents Label22 As Label
    Friend WithEvents Label As Label
    Friend WithEvents Labelmilisegundos As Label
    Friend WithEvents Labelsegundos As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Labelsegundotiempo As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Botonstop As Button
    Friend WithEvents btonreset As Button
    Friend WithEvents Labelminutotiempo As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Boton1min As Button
    Friend WithEvents Boton5min As Button
    Friend WithEvents Timer2 As Timer
End Class
