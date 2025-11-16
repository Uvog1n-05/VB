 ' SlideAnimator.vb
 ' Purpose: Simple utility class that animates a control sliding into
 ' view. Uses a Timer to step the control's `Left` position until it
 ' reaches the target. Constructor accepts a control, direction and
 ' optional duration and callback.
 
Imports System
Imports System.Windows.Forms
Imports System.Drawing

Public Class SlideAnimator
    Private ReadOnly _ctrl As Control
    Private ReadOnly _timer As Timer
    Private ReadOnly _targetX As Integer
    Private _step As Integer
    Private ReadOnly _onComplete As Action

    Public Sub New(ctrl As Control, startFromRight As Boolean, Optional durationMs As Integer = 300, Optional onComplete As Action = Nothing)
        _ctrl = ctrl
        _onComplete = onComplete
        Dim parentWidth = If(ctrl.Parent IsNot Nothing, ctrl.Parent.ClientSize.Width, 0)
        Dim startX = If(startFromRight, parentWidth, -ctrl.Width)
        _targetX = 0
        _ctrl.Left = startX
        _ctrl.Top = 0
        _ctrl.Visible = True

        Dim frames = Math.Max(1, durationMs \ 15)
        Dim distance = Math.Abs(startX - _targetX)
        _step = Math.Max(1, CInt(Math.Ceiling(distance / frames)))

        _timer = New Timer()
        _timer.Interval = 15
        AddHandler _timer.Tick, AddressOf OnTick
    End Sub

    Public Sub Start()
        _timer.Start()
    End Sub

    Private Sub OnTick(sender As Object, e As EventArgs)
        If _ctrl.Left > _targetX Then
            _ctrl.Left = Math.Max(_targetX, _ctrl.Left - _step)
        ElseIf _ctrl.Left < _targetX Then
            _ctrl.Left = Math.Min(_targetX, _ctrl.Left + _step)
        End If

        If _ctrl.Left = _targetX Then
            _timer.Stop()
            RemoveHandler _timer.Tick, AddressOf OnTick
            _timer.Dispose()
            If _onComplete IsNot Nothing Then
                Try
                    _onComplete()
                Catch
                    ' ignore
                End Try
            End If
        End If
    End Sub
End Class
