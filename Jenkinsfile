node('Maui') {
    timestamps {
        timeout(time: 7200000, unit: 'MILLISECONDS') {
            // Generate unique version for each build
            // Use BUILD_NUMBER for revision, add prerelease suffix for non-merge builds
            def buildRevision = env.BUILD_NUMBER ?: '1'
            def versionSuffix = env.publishBranch?.contains(githubSourceBranch) ? '' : "-pre${buildRevision}"
            env.calculated_version = "${env.studio_version}.${buildRevision}${versionSuffix}"
            
            echo "Building version: ${env.calculated_version}"
            echo "Base version: ${env.studio_version}"
            echo "Revision number: ${buildRevision}"
            echo "Source branch: ${githubSourceBranch}"
            echo "Target branch: ${githubTargetBranch}"

            stage('Checkout') {
                try {
                    checkout scm
                } catch (Exception e) {
                    echo "Exception in checkout stage:\r\n${e}"
                    currentBuild.result = 'FAILURE'
                }
            }

            if (currentBuild.result != 'FAILURE') {
                stage('Install Software') {
                    try {
                        bat 'powershell.exe -ExecutionPolicy ByPass -File ./Install.ps1'
                    } catch(Exception e) {
                        echo "Exception in software installation stage \r\n${e}"
                        currentBuild.result = 'FAILURE'
                    }
                }
            }

            if (currentBuild.result != 'FAILURE') {
                stage('Build') {
                    try {
                        gitlabCommitStatus("Build") {
                            bat "powershell.exe -ExecutionPolicy ByPass -File build/build.ps1 -Script ${env.WORKSPACE}/build/build.cake -Target Build -StudioVersion ${env.studio_version} -revisionNumber ${env.BUILD_NUMBER} -TargetBranch ${githubTargetBranch} -NugetServerUrl ${env.nugetserverurls}"
                        }

                        def errors = findFiles(glob: '**/cireports/errorlogs/*.txt')
                        if (errors.size() > 0) {
                            currentBuild.result = 'FAILURE'
                        }

                    } catch (Exception e) {
                        echo "Exception in build stage:\r\n${e}"
                        currentBuild.result = 'FAILURE'
                    }
                }
            }

            if (currentBuild.result != 'FAILURE') {
                stage('Code Violation') {
                    try {
                        gitlabCommitStatus("Code violation") {
                            bat "powershell.exe -ExecutionPolicy ByPass -File build/build.ps1 -Script ${env.WORKSPACE}/build/build.cake -Target codeviolation"
                        }
                    } catch (Exception e) {
                        echo "Exception in code violation stage:\r\n${e}"
                        currentBuild.result = 'FAILURE'
                    }
                }
            }

            if (currentBuild.result != 'FAILURE' && env.publishBranch.contains(githubSourceBranch)) {
                stage('Publish to Nexus') {
                    try {
                        def commitURL = "https://gitea.syncfusion.com/api/v1/repos/essential-studio/Syncfusion.UITestHelper/pulls/${env.pullRequestId}/commits"
                        def commitsJson = bat(returnStdout: true, script: "curl -H \"Accept: application/json\" -u Syncfusion-Gitea:${env.GiteaBuildAutomation_PrivateToken} ${commitURL}")

                        def commitLines = commitsJson.split('\n')
                        def commitMessages = commitLines.findAll { it.contains('"message":') }
                        def releaseNotes = ""

                        commitMessages.each {
                            def message = it.split('"message":')[1].split(',')[0]
                            releaseNotes += message.replace('\\n', '').replace('"', '') + "\r\n"
                        }

                        if (releaseNotes) {
                            writeFile file: "${env.WORKSPACE}/cireports/releasenotes/releasenotes.txt", text: releaseNotes
                        } else {
                            writeFile file: "${env.WORKSPACE}/cireports/releasenotes/releasenotes.txt", text: "No commit details found for this job."
                        }

                        gitlabCommitStatus("Publish") {
                            echo "StudioVersion: ${env.studio_version}"
                            echo "Calculated Version: ${env.calculated_version}"
                            echo "Build Number: ${env.BUILD_NUMBER}"
                            echo "SourceBranch: ${githubSourceBranch}"
                            echo "TargetBranch: ${githubTargetBranch}"
                            echo "nugetapikey: ${env.nugetapikey}"
                            echo "nugetserverurl: ${env.nugetserverurls}"
                            echo "XAMLAWSAccessID: ${env.XAMLAWSAccessID}"
                            echo "XAMLAWSAccessKey: ${env.XAMLAWSAccessKey}"
                            echo "apiServerIP: ${env.apiServerIP}"
                            echo "apiServerPort: 8247"
                            echo "apiSiteName: Syncfusion.UITestHelper"
                            echo "apiServerUserName: ${env.apiServerUserName}"
                            echo "apiServerPassword: ${env.apiServerPassword}"
                            echo "revisionNumber: ${env.BUILD_NUMBER}"
                            bat """powershell.exe -ExecutionPolicy ByPass -File build/build.ps1 -Script ${env.WORKSPACE}/build/build.cake -Target publish \
                             -StudioVersion ${env.studio_version} -SourceBranch ${githubSourceBranch} -TargetBranch ${githubTargetBranch} \
                             -nugetapikey ${env.nugetapikey} -nugetserverurl ${env.nugetserverurls} \
                             -XAMLAWSAccessID ${env.XAMLAWSAccessID} -XAMLAWSAccessKey ${env.XAMLAWSAccessKey} \
                             -apiServerIP ${env.apiServerIP} -apiServerPort 8247 -apiSiteName Syncfusion.UITestHelper \
                             -apiServerUserName ${env.apiServerUserName} -apiServerPassword ${env.apiServerPassword} \
                             -revisionNumber ${env.BUILD_NUMBER}"""
                        }

                    } catch (Exception e) {
                        echo "Exception in publish stage:\r\n${e}"
                        currentBuild.result = 'FAILURE'
                    }
                }
            }

            stage('Delete Workspace') {
                def reports = findFiles(glob: '**/cireports/**/*.*')
                if (reports.size() > 0) {
                    archiveArtifacts artifacts: 'cireports/', excludes: null
                }
                step([$class: 'WsCleanup'])
            }
        }
    }
}
