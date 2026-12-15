## ADDED Requirements

### Requirement: Arm paragraph is the only tool rule for a subject
The subject prompt of the plan SHALL state, in the part that is the same for every arm, that the arm paragraph is the only rule about tools for the task, that instructions elsewhere in the subject's context that ask for a tool call do not apply, and that a call outside the arm makes the run invalid even when it is refused. It SHALL state that the tool-call list contains the `ToolSearch` call and does not contain the hand-back of the reply.

#### Scenario: Prompts still differ only in the arm paragraph
- **WHEN** the prompts of the three arms for one task are compared
- **THEN** the added sentence is word for word the same in all three

#### Scenario: Instruction of another server
- **WHEN** a subject's context holds an instruction of an MCP server to call one of its tools first
- **THEN** the subject prompt tells the subject that this instruction does not apply to the task

### Requirement: Grading rules
The plan SHALL contain a `Grading` section that states that equivalent spellings of the same value count as the same value (the HOCON booleans `on`, `true`, `yes` and `off`, `false`, `no`; a duration or a size with the same amount in another notation) and that a criterion is applied the same way to every answer.

#### Scenario: Boolean spelled differently
- **WHEN** a criterion requires `enabled = false` and an answer sets `enabled = off`
- **THEN** the criterion is met with respect to that value

### Requirement: Grader notes in the report
The report format SHALL contain a `Grader notes` section that lists every criterion that was not graded and every case in which the grader graded the same value differently for different answers, with the largest possible effect on the criteria sum of each arm.

#### Scenario: Uneven grading
- **WHEN** a grader grades the same value as met for one answer and as not met for another
- **THEN** the grades are kept, and the report names the task, the criterion, the runs and by how many criteria the sum of an arm could differ

#### Scenario: Nothing to note
- **WHEN** no criterion was left ungraded and no uneven grading was found
- **THEN** the section says `none`
