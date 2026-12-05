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
                    Total += GetSquareCount({Column, Row}, Grid)
                End If
            Next
        Next
        Return Total
    End Function
    '.#...
    '....#
    '.....
    '#....
    '...#.

    Function GetSquareCount(CoOrds() as integer, Grid as String()) as integer
        Dim Count as integer = 0, Diff(1) as Integer, Test1 as String, Test2 as string
        For each CoOrd as Integer() in GetPossibleVerticies(CoOrds, Grid)
            Diff = {CoOrd(0) - CoOrds(0), CoOrd(1) - CoOrds(1)}
            Try
                Test1 = Grid(CoOrd(1) + Diff(0))(CoOrd(0) - Diff(1))
                test2 = Grid(CoOrds(1) + Diff(0))(CoOrds(0) - Diff(1))
                If Grid(CoOrd(1) + Diff(0))(CoOrd(0) - Diff(1)) = "#" and Grid(CoOrds(1) + Diff(0))(CoOrds(0) - Diff(1)) = "#"
                    Count += 1
                End If
            Catch Ex as Exception
            End Try
        Next
        Return Count
    End Function

    Function GetPossibleVerticies(CoOrds() as Integer, Grid as String()) as List(Of Integer())
        Dim TheList as New List(Of Integer())
        For Row as integer = CoOrds(1) To Grid.Length - 1
            For Column as integer = CoOrds(0) + 1 To Grid(0).Length - 1
                If Grid(Row)(Column) = "#"
                    TheList.Add({Column, Row})
                End If
            Next
        Next
        Return TheList
    End Function

    Function GetInput() as String()
        Return Io.file.readalltext(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory + "../../../", "Input.txt")).Trim.Split(Environment.NewLine)
    End Function
End Module
