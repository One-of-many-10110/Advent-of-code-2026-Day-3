Imports System

Module Program
    Sub Main(Args As String())
        Console.WriteLine($"The final square count was {CountTrees(GetInput())}")
    End Sub

    Function CountTrees(Grid as String()) as Integer
        Dim Total as integer = 0
        For Row as integer = 0 to Grid.Length - 1
            For Column as integer = 0 to Grid(0).Length - 1
                If Grid(Row)(Column) = "#"
                    Total += GetSquareCount({Row, Column}, Grid)
                End If
            Next
        Next
        Return Total
    End Function

    Function GetSquareCount(CoOrds() as integer, Grid as String()) as integer
        Dim Count as integer = 0, LoopNum as integer
        Do
            LoopNum += 1
            Try
                If Grid(CoOrds(0) + LoopNum)(CoOrds(1)) = "#"
                    If Grid(CoOrds(0) + LoopNum)(CoOrds(1) + LoopNum) = "#" and Grid(CoOrds(0))(CoOrds(1) + LoopNum) = "#"
                        Count += 1
                    End If
                End If
            Catch Ex as Exception
                Return Count
            End Try
        Loop
    End Function

    Function GetInput() as String()
        Return Io.file.readalltext(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "../../../", "Input.txt")).Trim.Split(Environment.NewLine)
    End Function
End Module
