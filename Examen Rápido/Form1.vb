Public Class Form1
    Dim minutos As Integer = 0
    Dim segundos As Integer = 0
    Dim milisegundos As Integer = 0
    Dim corriendo As Boolean = False
    Dim mintemp As Integer = 0
    Dim segtemp As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 1
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        milisegundos += 1

        If milisegundos = 100 Then
            milisegundos = 0
            segundos += 1
        End If

        If segundos = 60 Then
            segundos = 0
            minutos += 1
        End If

        Labelminutos.Text = minutos.ToString("00")
        Labelsegundos.Text = segundos.ToString("00")
        Labelmilisegundos.Text = milisegundos.ToString("00")

    End Sub

    Private Sub BotonStartStop_Click(sender As Object, e As EventArgs) Handles botonstartstop.Click
        If corriendo = False Then
            Timer1.Start()
            corriendo = True
            botonstartstop.Text = "Stop"
        Else
            Timer1.Stop()
            corriendo = False
            botonstartstop.Text = "Start"
        End If

    End Sub

    Private Sub BotonReset_Click(sender As Object, e As EventArgs) Handles BotonReset.Click
        Timer1.Stop()
        corriendo = False

        minutos = 0
        segundos = 0
        milisegundos = 0

        Labelminutos.Text = "00"
        Labelsegundos.Text = "00"
        Labelmilisegundos.Text = "00"

        botonstartstop.Text = "Start"
    End Sub


    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If segtemp = 0 Then
            If mintemp = 0 Then
                Timer2.Stop()

                Exit Sub
            Else
                mintemp -= 1
                segtemp = 59
            End If
        Else
            segtemp -= 1
        End If

        Labelminutotiempo.Text = mintemp.ToString("00")
        Labelsegundotiempo.Text = segtemp.ToString("00")
    End Sub

    Private Sub Boton5min_Click(sender As Object, e As EventArgs) Handles Boton5min.Click
        mintemp = 5
        segtemp = 0
        Labelminutotiempo.Text = "05"
        Labelsegundotiempo.Text = "00"
        Timer2.Start()
    End Sub

    Private Sub Boton1min_Click(sender As Object, e As EventArgs) Handles Boton1min.Click
        mintemp = 1
        segtemp = 0
        Labelminutotiempo.Text = "01"
        Labelsegundotiempo.Text = "00"
        Timer2.Start()
    End Sub

    Private Sub Botonstop_Click(sender As Object, e As EventArgs) Handles Botonstop.Click
        Timer2.Stop()
    End Sub

    Private Sub btonreset_Click(sender As Object, e As EventArgs) Handles btonreset.Click
        Timer2.Stop()
        mintemp = 0
        segtemp = 0
        Labelminutotiempo.Text = "00"
        Labelsegundotiempo.Text = "00"
    End Sub
End Class

