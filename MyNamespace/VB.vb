Public Class VB
    Public ReadOnly OApplication As New Object
    Public ReadOnly oUser As New Object
    Public ReadOnly oComputer As New Object
    Public ReadOnly oSettings As New Object
    Public ReadOnly sUsername As String
    Public ReadOnly sComputername As String

    Public Sub New()
        OApplication = My.Application
        oUser = My.User
        oComputer = My.Computer
        oSettings = My.Settings

        sUsername = My.User.Name.ToString
        sComputername = My.Computer.Name.ToString
    End Sub

    Private Sub Test()

    End Sub
End Class
