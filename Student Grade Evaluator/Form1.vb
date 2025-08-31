Public Class label
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        ' Input
        Dim studentName As String = txt1.Text
        Dim quiz1 As Double = Val(txt2.Text)
        Dim quiz2 As Double = Val(txt3.Text)
        Dim quiz3 As Double = Val(txt4.Text)
        Dim midterm As Double = Val(txt5.Text)
        Dim finalExam As Double = Val(txt6.Text)

        ' Compute Quiz Average
        Dim quizAverage As Double = (quiz1 + quiz2 + quiz3) / 3

        ' Compute Final Grade
        Dim finalGrade As Double = (quizAverage * 0.3) + (midterm * 0.3) + (finalExam * 0.4)

        ' Determine Remark
        Dim remark As String
        If finalGrade >= 75 Then
            remark = "Passed"
        Else
            remark = "Failed"
        End If

        ' Output
        Dim output As String = "Student Name: " & studentName & vbCrLf &
                               "Quiz Average: " & Math.Round(quizAverage, 2) & vbCrLf &
                               "Midterm: " & midterm & vbCrLf &
                               "Final Exam: " & finalExam & vbCrLf &
                               "Final Grade: " & Math.Round(finalGrade, 2) & vbCrLf &
                               "Remark: " & remark

        MessageBox.Show(output, "Grade Evaluator")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Clear all input fields
        txt1.Clear()
        txt2.Clear()
        txt2.Clear()
        txt3.Clear()
        txt4.Clear()
        txt5.Clear()
        txt6.Clear()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ' Exit the program
        Me.Close()
    End Sub
End Class