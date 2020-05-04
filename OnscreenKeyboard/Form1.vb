Imports System.Runtime.InteropServices

Public Class frmMain_
    Private WithEvents kbHook As New KeyboardHook
    Public Shared defBackColor As Color = Color.Transparent
    Public Shared GlobalHighlight As Color = Color.Blue
    Public Shared GlobalForeColor As Color = Color.Yellow
    Public Shared Background As Color = Color.Green
    Private Buttons As New List(Of Control)

    Private Structure MSLLHOOKSTRUCT
        Public pt As Point
        Public mouseData As Int32
        Public flags As Int32
        Public time As Int32
        Public extra As IntPtr
    End Structure

    Private _mouseHook As IntPtr
    Private Const WH_MOUSE_LL As Int32 = 14

    Private Delegate Function MouseHookDelegate(ByVal nCode As Int32, ByVal wParam As IntPtr, ByRef lParam As MSLLHOOKSTRUCT) As Int32
    <MarshalAs(UnmanagedType.FunctionPtr)> Private _mouseProc As MouseHookDelegate
    Private Declare Function SetWindowsHookExW Lib "user32.dll" (ByVal idHook As Int32, ByVal HookProc As MouseHookDelegate, ByVal hInstance As IntPtr, ByVal wParam As Int32) As IntPtr
    Private Declare Function UnhookWindowsHookEx Lib "user32.dll" (ByVal hook As IntPtr) As Boolean
    Private Declare Function CallNextHookEx Lib "user32.dll" (ByVal idHook As Int32, ByVal nCode As Int32, ByVal wParam As IntPtr, ByRef lParam As MSLLHOOKSTRUCT) As Int32
    Private Declare Function GetCurrentThreadId Lib "kernel32.dll" () As Integer
    Private Declare Function GetModuleHandleW Lib "kernel32.dll" (ByVal fakezero As IntPtr) As IntPtr


    Public Function HookMouse() As Boolean
        Debug.Print("Mouse Hooked")
        If _mouseHook = IntPtr.Zero Then
            _mouseProc = New MouseHookDelegate(AddressOf MouseHookProc)
            _mouseHook = SetWindowsHookExW(WH_MOUSE_LL, _mouseProc, GetModuleHandleW(IntPtr.Zero), 0)
        End If
        Return _mouseHook <> IntPtr.Zero
    End Function

    Public Sub UnHookMouse()
        Debug.Print("Mouse UnHooked")
        If _mouseHook = IntPtr.Zero Then Return
        UnhookWindowsHookEx(_mouseHook)
        _mouseHook = IntPtr.Zero
    End Sub

    Private Function MouseHookProc(ByVal nCode As Int32, ByVal wParam As IntPtr, ByRef lParam As MSLLHOOKSTRUCT) As Int32
        'Debug.Print("Message = {0}, x={1}, y={2}", wParam.ToInt32, lParam.pt.X, lParam.pt.Y)
        If wParam.ToInt32 = 513 Then
            m1.BackColor = GlobalHighlight
        End If
        If wParam.ToInt32 = 514 Then
            m1.BackColor = Color.Transparent
        End If
        If wParam.ToInt32 = 516 Then
            m2.BackColor = GlobalHighlight
        End If
        If wParam.ToInt32 = 517 Then
            m2.BackColor = Color.Transparent
        End If
        If wParam.ToInt32 = 519 Then
            btnMid.BackColor = GlobalHighlight
        End If
        If wParam.ToInt32 = 520 Then
            btnMid.BackColor = Color.Transparent
        End If
        If wParam.ToInt32 = 512 Then
            m3.BackColor = GlobalHighlight
        End If

        Return CallNextHookEx(WH_MOUSE_LL, nCode, wParam, lParam)
    End Function

    Private Sub kbHook_KeyDown(ByVal Key As System.Windows.Forms.Keys) Handles kbHook.KeyDown
        caseDown(Key)
    End Sub
    Private Sub kbHook_KeyUp(ByVal Key As System.Windows.Forms.Keys) Handles kbHook.KeyUp
        caseUp(Key)
    End Sub

    Private Sub caseUp(key As Keys)
        Select Case key
            Case Keys.Escape
                Esc.BackColor = defBackColor
            Case Keys.Oemtilde
                tilda.BackColor = defBackColor
            Case Keys.D1
                btn1.BackColor = defBackColor
            Case Keys.D2
                btn2.BackColor = defBackColor
            Case Keys.D3
                btn3.BackColor = defBackColor
            Case Keys.D4
                btn4.BackColor = defBackColor
            Case Keys.D5
                btn5.BackColor = defBackColor
            Case Keys.D6
                btn6.BackColor = defBackColor
            Case Keys.D7
                btn7.BackColor = defBackColor
            Case Keys.D8
                btn8.BackColor = defBackColor
            Case Keys.D9
                btn9.BackColor = defBackColor
            Case Keys.D0
                btn0.BackColor = defBackColor
            Case Keys.Subtract
                btnDash.BackColor = defBackColor
            Case Keys.Add
                btnEqual.BackColor = defBackColor
            Case Keys.Back
                btnBack.BackColor = defBackColor
            Case Keys.XButton1
                m1.BackColor = defBackColor
            Case Keys.MButton
                btnMid.BackColor = defBackColor
            Case Keys.XButton2
                m2.BackColor = defBackColor
            Case Keys.Tab
                tab.BackColor = defBackColor
            Case Keys.Q
                q.BackColor = defBackColor
            Case Keys.W
                w.BackColor = defBackColor
            Case Keys.E
                btnE.BackColor = defBackColor
            Case Keys.R
                r.BackColor = defBackColor
            Case Keys.T
                t.BackColor = defBackColor
            Case Keys.Y
                y.BackColor = defBackColor
            Case Keys.U
                u.BackColor = defBackColor
            Case Keys.I
                i.BackColor = defBackColor
            Case Keys.O
                o.BackColor = defBackColor
            Case Keys.P
                p.BackColor = defBackColor
            Case Keys.OemOpenBrackets
                btnOpenBrack.BackColor = defBackColor
            Case Keys.OemCloseBrackets
                btnCloseBrack.BackColor = defBackColor
            Case Keys.OemBackslash
                Backslash.BackColor = defBackColor
            Case Keys.CapsLock
                caps.BackColor = defBackColor
            Case Keys.A
                a.BackColor = defBackColor
            Case Keys.S
                s.BackColor = defBackColor
            Case Keys.D
                d.BackColor = defBackColor
            Case Keys.F
                f.BackColor = defBackColor
            Case Keys.G
                g.BackColor = defBackColor
            Case Keys.H
                h.BackColor = defBackColor
            Case Keys.J
                j.BackColor = defBackColor
            Case Keys.K
                k.BackColor = defBackColor
            Case Keys.L
                l.BackColor = defBackColor
            Case Keys.OemSemicolon
                semicolon.BackColor = defBackColor
            Case Keys.OemQuotes
                post.BackColor = defBackColor
            Case Keys.Enter
                btnEnter.BackColor = defBackColor
            Case Keys.LShiftKey
                lShift.BackColor = defBackColor
            Case Keys.Z
                z.BackColor = defBackColor
            Case Keys.X
                x.BackColor = defBackColor
            Case Keys.C
                c.BackColor = defBackColor
            Case Keys.V
                v.BackColor = defBackColor
            Case Keys.B
                b.BackColor = defBackColor
            Case Keys.N
                n.BackColor = defBackColor
            Case Keys.M
                m.BackColor = defBackColor
            Case Keys.Oemcomma
                comma.BackColor = defBackColor
            Case Keys.OemPeriod
                period.BackColor = defBackColor
            Case Keys.OemQuestion
                forwardSlash.BackColor = defBackColor
            Case Keys.RShiftKey
                rShift.BackColor = defBackColor
            Case Keys.LControlKey
                lCtrl.BackColor = defBackColor
            Case Keys.LWin
                WinKey.BackColor = defBackColor
            Case Keys.Alt
                lAlt.BackColor = defBackColor
                rAlt.BackColor = defBackColor
            Case Keys.Space
                space.BackColor = defBackColor
            Case Keys.RControlKey
                rCtrl.BackColor = defBackColor
        End Select
    End Sub

    Private Sub caseDown(key As Keys)
        Select Case key
            Case Keys.Escape
                Esc.BackColor = GlobalHighlight
            Case Keys.Oemtilde
                tilda.BackColor = GlobalHighlight
            Case Keys.D1
                btn1.BackColor = GlobalHighlight
            Case Keys.D2
                btn2.BackColor = GlobalHighlight
            Case Keys.D3
                btn3.BackColor = GlobalHighlight
            Case Keys.D4
                btn4.BackColor = GlobalHighlight
            Case Keys.D5
                btn5.BackColor = GlobalHighlight
            Case Keys.D6
                btn6.BackColor = GlobalHighlight
            Case Keys.D7
                btn7.BackColor = GlobalHighlight
            Case Keys.D8
                btn8.BackColor = GlobalHighlight
            Case Keys.D9
                btn9.BackColor = GlobalHighlight
            Case Keys.D0
                btn0.BackColor = GlobalHighlight
            Case Keys.Subtract
                btnDash.BackColor = GlobalHighlight
            Case Keys.Add
                btnEqual.BackColor = GlobalHighlight
            Case Keys.Back
                btnBack.BackColor = GlobalHighlight
            Case Keys.XButton1
                m1.BackColor = GlobalHighlight
            Case Keys.MButton
                btnMid.BackColor = GlobalHighlight
            Case Keys.XButton2
                m2.BackColor = GlobalHighlight
            Case Keys.Tab
                tab.BackColor = GlobalHighlight
            Case Keys.Q
                q.BackColor = GlobalHighlight
            Case Keys.W
                w.BackColor = GlobalHighlight
            Case Keys.E
                btnE.BackColor = GlobalHighlight
            Case Keys.R
                r.BackColor = GlobalHighlight
            Case Keys.T
                t.BackColor = GlobalHighlight
            Case Keys.Y
                y.BackColor = GlobalHighlight
            Case Keys.U
                u.BackColor = GlobalHighlight
            Case Keys.I
                i.BackColor = GlobalHighlight
            Case Keys.O
                o.BackColor = GlobalHighlight
            Case Keys.P
                p.BackColor = GlobalHighlight
            Case Keys.OemOpenBrackets
                btnOpenBrack.BackColor = GlobalHighlight
            Case Keys.OemCloseBrackets
                btnCloseBrack.BackColor = GlobalHighlight
            Case Keys.OemBackslash
                Backslash.BackColor = GlobalHighlight
            Case Keys.CapsLock
                caps.BackColor = GlobalHighlight
            Case Keys.A
                a.BackColor = GlobalHighlight
            Case Keys.S
                s.BackColor = GlobalHighlight
            Case Keys.D
                d.BackColor = GlobalHighlight
            Case Keys.F
                f.BackColor = GlobalHighlight
            Case Keys.G
                g.BackColor = GlobalHighlight
            Case Keys.H
                h.BackColor = GlobalHighlight
            Case Keys.J
                j.BackColor = GlobalHighlight
            Case Keys.K
                k.BackColor = GlobalHighlight
            Case Keys.L
                l.BackColor = GlobalHighlight
            Case Keys.OemSemicolon
                semicolon.BackColor = GlobalHighlight
            Case Keys.OemQuotes
                post.BackColor = GlobalHighlight
            Case Keys.Enter
                btnEnter.BackColor = GlobalHighlight
            Case Keys.LShiftKey
                lShift.BackColor = GlobalHighlight
            Case Keys.Z
                z.BackColor = GlobalHighlight
            Case Keys.X
                x.BackColor = GlobalHighlight
            Case Keys.C
                c.BackColor = GlobalHighlight
            Case Keys.V
                v.BackColor = GlobalHighlight
            Case Keys.B
                b.BackColor = GlobalHighlight
            Case Keys.N
                n.BackColor = GlobalHighlight
            Case Keys.M
                m.BackColor = GlobalHighlight
            Case Keys.Oemcomma
                comma.BackColor = GlobalHighlight
            Case Keys.OemPeriod
                period.BackColor = GlobalHighlight
            Case Keys.OemQuestion
                forwardSlash.BackColor = GlobalHighlight
            Case Keys.RShiftKey
                rShift.BackColor = GlobalHighlight
            Case Keys.LControlKey
                lCtrl.BackColor = GlobalHighlight
            Case Keys.LWin
                WinKey.BackColor = GlobalHighlight
            Case Keys.Alt
                lAlt.BackColor = GlobalHighlight
                rAlt.BackColor = GlobalHighlight
            Case Keys.Space
                space.BackColor = GlobalHighlight
            Case Keys.RControlKey
                rCtrl.BackColor = GlobalHighlight
        End Select
    End Sub

    Private Sub frmMain__Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HookMouse()

        Buttons.Add(Me.Esc)
        Buttons.Add(Me.tilda)
        Buttons.Add(Me.btn1)
        Buttons.Add(Me.btn2)
        Buttons.Add(Me.btn3)
        Buttons.Add(Me.btn4)
        Buttons.Add(Me.btn5)
        Buttons.Add(Me.btn6)
        Buttons.Add(Me.btn7)
        Buttons.Add(Me.btn8)
        Buttons.Add(Me.btn9)
        Buttons.Add(Me.btn0)
        Buttons.Add(Me.btnDash)
        Buttons.Add(Me.btnEqual)
        Buttons.Add(Me.btnBack)
        Buttons.Add(Me.m1)
        Buttons.Add(Me.btnMid)
        Buttons.Add(Me.m2)
        Buttons.Add(Me.tab)
        Buttons.Add(Me.q)
        Buttons.Add(Me.w)
        Buttons.Add(Me.btnE)
        Buttons.Add(Me.r)
        Buttons.Add(Me.t)
        Buttons.Add(Me.y)
        Buttons.Add(Me.u)
        Buttons.Add(Me.i)
        Buttons.Add(Me.o)
        Buttons.Add(Me.p)
        Buttons.Add(Me.btnOpenBrack)
        Buttons.Add(Me.btnCloseBrack)
        Buttons.Add(Me.Backslash)
        Buttons.Add(Me.caps)
        Buttons.Add(Me.a)
        Buttons.Add(Me.s)
        Buttons.Add(Me.d)
        Buttons.Add(Me.f)
        Buttons.Add(Me.g)
        Buttons.Add(Me.h)
        Buttons.Add(Me.j)
        Buttons.Add(Me.k)
        Buttons.Add(Me.l)
        Buttons.Add(Me.semicolon)
        Buttons.Add(Me.post)
        Buttons.Add(Me.btnEnter)
        Buttons.Add(Me.lShift)
        Buttons.Add(Me.z)
        Buttons.Add(Me.x)
        Buttons.Add(Me.c)
        Buttons.Add(Me.v)
        Buttons.Add(Me.b)
        Buttons.Add(Me.n)
        Buttons.Add(Me.m)
        Buttons.Add(Me.comma)
        Buttons.Add(Me.period)
        Buttons.Add(Me.forwardSlash)
        Buttons.Add(Me.rShift)
        Buttons.Add(Me.lCtrl)
        Buttons.Add(Me.WinKey)
        Buttons.Add(Me.lAlt)
        Buttons.Add(Me.rAlt)
        Buttons.Add(Me.space)
        Buttons.Add(Me.rCtrl)

        For Each btn In Buttons
            btn.BackColor = defBackColor
        Next

        Me.BackColor = Background
    End Sub

    Private Sub BackgroundToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles BackgroundToolStripMenuItem1.Click
        Dim dialog As ColorPicker
        dialog = New ColorPicker
        Dim result As DialogResult = dialog.ShowDialog(Me)
        If result = DialogResult.OK Then
            Me.BackColor = dialog.ColorValue
        End If
    End Sub

    Private Sub FontToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FontToolStripMenuItem.Click
        Dim dialog As ColorPicker
        dialog = New ColorPicker
        Dim result As DialogResult = dialog.ShowDialog(Me)
        If result = DialogResult.OK Then
            For Each btn In Buttons
                btn.ForeColor = dialog.ColorValue
            Next
        End If
    End Sub

    Private Sub HighlightToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HighlightToolStripMenuItem.Click
        Dim dialog As ColorPicker
        dialog = New ColorPicker
        Dim result As DialogResult = dialog.ShowDialog(Me)
        If result = DialogResult.OK Then
            GlobalHighlight = dialog.ColorValue
        End If
    End Sub

    Private Sub tmrMain_Tick(sender As Object, e As EventArgs) Handles tmrMain.Tick
        m3.BackColor = Color.Transparent
    End Sub
End Class

Public Class KeyboardHook

    <DllImport("User32.dll", CharSet:=CharSet.Auto, CallingConvention:=CallingConvention.StdCall)> _
    Private Overloads Shared Function SetWindowsHookEx(ByVal idHook As Integer, ByVal HookProc As KBDLLHookProc, ByVal hInstance As IntPtr, ByVal wParam As Integer) As Integer
    End Function
    <DllImport("User32.dll", CharSet:=CharSet.Auto, CallingConvention:=CallingConvention.StdCall)> _
    Private Overloads Shared Function CallNextHookEx(ByVal idHook As Integer, ByVal nCode As Integer, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As Integer
    End Function
    <DllImport("User32.dll", CharSet:=CharSet.Auto, CallingConvention:=CallingConvention.StdCall)> _
    Private Overloads Shared Function UnhookWindowsHookEx(ByVal idHook As Integer) As Boolean
    End Function

    <StructLayout(LayoutKind.Sequential)> _
    Private Structure KBDLLHOOKSTRUCT
        Public vkCode As UInt32
        Public scanCode As UInt32
        Public flags As KBDLLHOOKSTRUCTFlags
        Public time As UInt32
        Public dwExtraInfo As UIntPtr
    End Structure

    <Flags()> _
    Private Enum KBDLLHOOKSTRUCTFlags As UInt32
        LLKHF_EXTENDED = &H1
        LLKHF_INJECTED = &H10
        LLKHF_ALTDOWN = &H20
        LLKHF_UP = &H80
    End Enum

    Public Shared Event KeyDown(ByVal Key As Keys)
    Public Shared Event KeyUp(ByVal Key As Keys)

    Private Const WH_KEYBOARD_LL As Integer = 13
    Private Const HC_ACTION As Integer = 0
    Private Const WM_KEYDOWN = &H100
    Private Const WM_KEYUP = &H101
    Private Const WM_SYSKEYDOWN = &H104
    Private Const WM_SYSKEYUP = &H105

    Private Delegate Function KBDLLHookProc(ByVal nCode As Integer, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As Integer

    Private KBDLLHookProcDelegate As KBDLLHookProc = New KBDLLHookProc(AddressOf KeyboardProc)
    Private HHookID As IntPtr = IntPtr.Zero

    Private Function KeyboardProc(ByVal nCode As Integer, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As Integer
        If (nCode = HC_ACTION) Then
            Dim struct As KBDLLHOOKSTRUCT
            Select Case wParam
                Case WM_KEYDOWN, WM_SYSKEYDOWN
                    RaiseEvent KeyDown(CType(CType(Marshal.PtrToStructure(lParam, struct.GetType()), KBDLLHOOKSTRUCT).vkCode, Keys))
                Case WM_KEYUP, WM_SYSKEYUP
                    RaiseEvent KeyUp(CType(CType(Marshal.PtrToStructure(lParam, struct.GetType()), KBDLLHOOKSTRUCT).vkCode, Keys))
            End Select
        End If
        Return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam)
    End Function

    Public Sub New()
        HHookID = SetWindowsHookEx(WH_KEYBOARD_LL, KBDLLHookProcDelegate, System.Runtime.InteropServices.Marshal.GetHINSTANCE(System.Reflection.Assembly.GetExecutingAssembly.GetModules()(0)).ToInt32, 0)
        If HHookID = IntPtr.Zero Then
            Throw New Exception("Could not set keyboard hook")
        End If
    End Sub

    Protected Overrides Sub Finalize()
        If Not HHookID = IntPtr.Zero Then
            UnhookWindowsHookEx(HHookID)
        End If
        MyBase.Finalize()
    End Sub

End Class